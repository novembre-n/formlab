import './style.css'
import { birthdayRule, codeRule, emailRule, nicknameRule, phoneRule } from './rules'

type Profile = {
  id: string
  nickname: string
  email: string
  phone: string
  birthday: string
}

type FieldKey = 'nickname' | 'email' | 'phone' | 'birthday' | 'code'

const form = document.querySelector<HTMLFormElement>('#profile-form')
const nicknameInput = document.querySelector<HTMLInputElement>('#nickname')
const emailInput = document.querySelector<HTMLInputElement>('#email')
const phoneInput = document.querySelector<HTMLInputElement>('#phone')
const birthdayInput = document.querySelector<HTMLInputElement>('#birthday')
const submitButton = form?.querySelector<HTMLButtonElement>('button[type="submit"]')
const profilesBody = document.querySelector<HTMLTableSectionElement>('#profiles')
const codeInputs = Array.from(document.querySelectorAll<HTMLInputElement>('[data-code]'))
const codeGroup = codeInputs[0]?.parentElement ?? null

async function loadProfiles(): Promise<void> {
  if (!profilesBody) {
    return
  }

  try {
    const response = await fetch('/api/profiles')

    if (!response.ok) {
      showMessage('Could not load the profiles.', 'text-red-600')
      return
    }

    const profiles = (await response.json()) as Profile[]

    if (profiles.length === 0) {
      showMessage('No profiles yet.', 'text-slate-500')
      return
    }

    const rows = profiles.map((profile) => {
      const row = document.createElement('tr')
      row.className = 'border-b border-slate-200'

      for (const value of [profile.nickname, profile.email, profile.phone, profile.birthday]) {
        const cell = document.createElement('td')
        cell.className = 'px-2 py-2'
        cell.textContent = value
        row.append(cell)
      }

      return row
    })

    profilesBody.replaceChildren(...rows)
  } catch {
    showMessage('Could not load the profiles.', 'text-red-600')
  }
}

function showMessage(text: string, className: string): void {
  if (!profilesBody) {
    return
  }

  const row = document.createElement('tr')
  const cell = document.createElement('td')
  cell.colSpan = 4
  cell.className = `px-2 py-3 text-sm ${className}`
  cell.textContent = text
  row.append(cell)
  profilesBody.replaceChildren(row)
}

function codeValue(): string {
  return codeInputs.map((input) => input.value).join('')
}

const fields: { key: FieldKey; input: HTMLInputElement | null; rule: (value: string) => string | null }[] = [
  { key: 'nickname', input: nicknameInput, rule: nicknameRule },
  { key: 'email', input: emailInput, rule: emailRule },
  { key: 'phone', input: phoneInput, rule: phoneRule },
  { key: 'birthday', input: birthdayInput, rule: birthdayRule },
]

function setError(key: FieldKey, message: string | null): void {
  const element = document.querySelector<HTMLParagraphElement>(`#${key}-error`)

  if (element) {
    element.textContent = message ?? ''
  }
}

const messages: Record<FieldKey, string | null> = {
  nickname: null,
  email: null,
  phone: null,
  birthday: null,
  code: null,
}

// Form order. Submit checks and focuses fields in this order.
const fieldKeys: FieldKey[] = ['nickname', 'email', 'phone', 'birthday', 'code']

function isFieldKey(key: string): key is FieldKey {
  return fieldKeys.some((fieldKey) => fieldKey === key)
}

function renderErrors(): void {
  for (const key of fieldKeys) {
    setError(key, messages[key])
  }
}

function validateField(key: FieldKey): void {
  if (key === 'code') {
    messages.code = codeRule(codeValue())
    return
  }

  const field = fields.find((field) => field.key === key)

  if (field) {
    messages[key] = field.rule(field.input?.value ?? '')
  }
}

function focusField(key: FieldKey): void {
  if (key === 'code') {
    const box = codeInputs.find((input) => input.value === '') ?? codeInputs[0]
    box?.focus()
    return
  }

  fields.find((field) => field.key === key)?.input?.focus()
}

for (const { key, input } of fields) {
  input?.addEventListener('input', () => {
    validateField(key)
    renderErrors()
  })

  input?.addEventListener('blur', () => {
    validateField(key)
    renderErrors()
  })
}

if (codeGroup) {
  codeGroup.addEventListener('focusout', (event) => {
    if (event.relatedTarget instanceof Node && codeGroup.contains(event.relatedTarget)) {
      return
    }

    validateField('code')
    renderErrors()
  })
}

form?.addEventListener('submit', async (event) => {
  event.preventDefault()

  for (const key of fieldKeys) {
    validateField(key)
  }

  const firstInvalidKey = fieldKeys.find((key) => messages[key] !== null) ?? null

  if (firstInvalidKey !== null) {
    renderErrors()
    focusField(firstInvalidKey)
    return
  }

  try {
    const response = await fetch('/api/profiles', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        nickname: nicknameInput?.value ?? '',
        email: emailInput?.value ?? '',
        phone: phoneInput?.value ?? '',
        birthday: birthdayInput?.value ?? '',
        code: codeValue(),
      }),
    })

    if (response.status === 400) {
      const problem = (await response.json()) as { errors?: Record<string, string[]> } | null
      const errors: Record<string, string[]> = problem?.errors ?? {}
      const keys = Object.keys(errors).filter(isFieldKey)

      if (keys.length === 0) {
        showMessage('Could not save the profile.', 'text-red-600')
        return
      }

      for (const key of keys) {
        messages[key] = errors[key][0] ?? null
      }

      renderErrors()
      focusField(keys[0])
      return
    }

    if (!response.ok) {
      showMessage('Could not save the profile.', 'text-red-600')
      return
    }

    form?.reset()
    await loadProfiles()
  } catch {
    showMessage('Could not save the profile.', 'text-red-600')
  }
})

codeInputs.forEach((input, index) => {
  input.addEventListener('input', () => {
    input.value = input.value.replace(/\D/g, '').slice(0, 1)

    validateField('code')
    renderErrors()

    if (input.value !== '' && index < codeInputs.length - 1) {
      codeInputs[index + 1].focus()
    }
  })

  input.addEventListener('keydown', (event) => {
    if (event.ctrlKey || event.metaKey || event.altKey) {
      return
    }

    if (event.key === 'Backspace' && input.value === '' && index > 0) {
      codeInputs[index - 1].focus()
      return
    }

    if (event.key === 'ArrowLeft' && index > 0) {
      event.preventDefault()
      codeInputs[index - 1].focus()
      return
    }

    if (event.key === 'ArrowRight' && index < codeInputs.length - 1) {
      event.preventDefault()
      codeInputs[index + 1].focus()
      return
    }

    if (/^[0-9]$/.test(event.key)) {
      event.preventDefault()
      input.value = event.key
      validateField('code')
      renderErrors()

      if (index < codeInputs.length - 1) {
        codeInputs[index + 1].focus()
      }
    }
  })

  input.addEventListener('focus', () => input.select())

  input.addEventListener('paste', (event) => {
    const digits = (event.clipboardData?.getData('text') ?? '').replace(/\D/g, '')

    if (digits === '') {
      return
    }

    event.preventDefault()

    digits
      .slice(0, codeInputs.length - index)
      .split('')
      .forEach((digit, offset) => {
        codeInputs[index + offset].value = digit
      })

    codeInputs[Math.min(index + digits.length, codeInputs.length - 1)].focus()
    validateField('code')
    renderErrors()
  })
})

// The markup ships the button disabled; enable it now that the submit handler is attached.
if (form && submitButton) {
  submitButton.disabled = false
}

loadProfiles()
