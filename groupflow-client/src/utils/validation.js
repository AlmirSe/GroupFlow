// client-side validation rules,
// Each validator takes the form values and returns { fieldName: "error message" }.
// empty object means the form is valid.
// NOTE: The API validates the same rules again on the server; the client
// check only gives the user fast feedback.

const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/

/** Removes fields without an error so the result only contains real errors. */
function compact(errors) {
  return Object.fromEntries(Object.entries(errors).filter(([, message]) => message))
}

export function validateLogin({ email, password }) {
  return compact({
    email: !EMAIL_PATTERN.test(email.trim()) ? 'Please enter a valid email address.' : null,
    password: !password ? 'Password is required.' : null,
  })
}

export function validateRegister({ email, password, confirmPassword }) {
  // Same password rules as ASP.NET Identity's defaults in the API.
  let passwordError = null
  if (password.length < 6) passwordError = 'Password must be at least 6 characters.'
  else if (!/[A-Z]/.test(password)) passwordError = 'Password must contain an uppercase letter.'
  else if (!/[a-z]/.test(password)) passwordError = 'Password must contain a lowercase letter.'
  else if (!/[^A-Za-z0-9]/.test(password)) passwordError = 'Password must contain a special character, e.g. ! or #.'

  return compact({
    email: !EMAIL_PATTERN.test(email.trim()) ? 'Please enter a valid email address.' : null,
    password: passwordError,
    confirmPassword: confirmPassword !== password ? 'Passwords do not match.' : null,
  })
}


export function validateCourse({ courseName, semester }) {
  const name = courseName.trim()
  let nameError = null
  if (!name) nameError = 'Course name is required.'
  else if (name.length < 2) nameError = 'Course name must be at least 2 characters.'
  else if (name.length > 100) nameError = 'Course name cannot exceed 100 characters.'

  return compact({
    courseName: nameError,
    // OsloMet format: year + H (autumn) or V (spring), e.g. 2026H
    semester: !/^\d{4}[HV]$/.test(semester) ? 'Please choose a semester.' : null,
  })
}


export function validateGroup({ groupName, projectTopic }) {
  const name = groupName.trim()
  const topic = projectTopic.trim()

  return compact({
    groupName: !name
      ? 'Group name is required.'
      : name.length > 100
        ? 'Group name cannot exceed 100 characters.'
        : null,
    projectTopic: !topic
      ? 'Project topic is required.'
      : topic.length > 200
        ? 'Project topic cannot exceed 200 characters.'
        : null,
  })
}


export function validateMember({ name, email, courseSessionId }) {
  const trimmedName = name.trim()

  return compact({
    name: !trimmedName
      ? 'Name is required.'
      : trimmedName.length > 100
        ? 'Name cannot exceed 100 characters.'
        : null,
    email: !EMAIL_PATTERN.test(email.trim()) ? 'Please enter a valid email address.' : null,
    courseSessionId: !courseSessionId ? 'Please choose a course.' : null,
  })
}