import axios from "axios"

const axiosInstance = axios.create({
  baseURL: "http://localhost:5221/api",
  headers: {
    "Content-Type": "application/json",
    accept: "*/*",
  },
})

export default axiosInstance
