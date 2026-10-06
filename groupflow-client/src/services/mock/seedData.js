// initial demo data for the mock backend
// Demo login accounts (documented in README):
//   Teacher (Admin): admin@groupflow.no   / Admin123
//   Student:         student@groupflow.no / Student123

export function createSeedData() {
  return {
    users: [
      { id: 1, email: 'admin@groupflow.no', password: 'Admin123', role: 'Admin' },
      { id: 2, email: 'student@groupflow.no', password: 'Student123', role: 'Student' },
    ],
  }
}