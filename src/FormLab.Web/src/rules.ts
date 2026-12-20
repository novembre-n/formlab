export function codeRule(value: string): string | null {
  if (value === '') {
    return 'The code is required.'
  }

  if (!/^[0-9]{6}$/.test(value)) {
    return 'The code must have exactly 6 digits.'
  }

  return null
}

export function nicknameRule(value: string): string | null {
  if (value === '') {
    return 'The nickname is required.'
  }

  if (value.length < 3 || value.length > 20) {
    return 'The nickname must have 3 to 20 characters.'
  }

  if (!/^[A-Za-z0-9_]+$/.test(value)) {
    return 'The nickname can contain only letters, digits, and underscore.'
  }

  return null
}

export function emailRule(value: string): string | null {
  if (value === '') {
    return 'The email is required.'
  }

  if (value.length > 254) {
    return 'The email must have 254 characters or fewer.'
  }

  if (!/^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$/.test(value)) {
    return 'The email is not valid.'
  }

  return null
}

export function phoneRule(value: string): string | null {
  if (value === '') {
    return 'The phone is required.'
  }

  if (!/^(?:\+33[1-9]|0[1-9])[0-9]{8}$/.test(value)) {
    return 'The phone must be 10 digits starting with 0, or +33 and 9 digits.'
  }

  return null
}

export function birthdayRule(value: string): string | null {
  if (value === '') {
    return 'The birthday is required.'
  }

  if (value < '1900-01-01') {
    return 'The birthday must be January 1, 1900 or later.'
  }

  const today = new Date().toISOString().slice(0, 10)

  if (value > today) {
    return 'The birthday cannot be in the future.'
  }

  return null
}