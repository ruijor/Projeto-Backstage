export const isAuthenticated = () => {
  const token = localStorage.getItem("authToken");
  const expiresAt = localStorage.getItem("authTokenExpiresAt");

  if (!token || !expiresAt) {
    return false;
  }

  const now = new Date().getTime();
  return now < Number(expiresAt);
};
