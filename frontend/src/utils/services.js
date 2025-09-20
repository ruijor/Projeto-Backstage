import api from "./api";

// Login Implementation
export const handleLogin = async (username, password, navigate, setError, setShowError) => {
  try {
    // 1. Faz a requisição de login
    const response = await api.post("/Auth/login", { username, password });
    const token = response.data.token;
    const expiresAt = new Date().getTime() + 6 * 60 * 60 * 1000; // 6 horas

    // 2. Guarda o token e tempo de expiração
    localStorage.setItem("authToken", token);
    localStorage.setItem("authTokenExpiresAt", expiresAt);

    // 3. Requisição para buscar dados do utilizador
    const userResponse = await api.get(`/Auth/username/${username}`);

    const userData = userResponse.data;
    const { location, ...userDataWithoutLocation } = userData;
    localStorage.setItem("userData", JSON.stringify(userDataWithoutLocation));

    // 4. Requisição para buscar imagem de perfil
    const mediaResponse = await api.get("/Media/list", {
      headers: {
        Authorization: `Bearer ${token}`,
      },
      params: {
        entityId: userResponse.data.id,
        entityType: "user-profilepic",
      },
    });

    const profilePicID = mediaResponse.data.length > 0 ? mediaResponse.data[0].id : 0;
    localStorage.setItem("ProfilePicID", profilePicID);

    // 5. Redireciona para /home
    navigate("/home");

  } catch (err) {
    setError(err.response?.data?.message || "Erro ao fazer login.");
    setShowError(true);
  }
};

export const registerUser = async (userData, navigate, setError, setShowError) => {
  try {
    const payload = {
      location: {
        postcode: userData.postalCode,
      },
      user: {
        username: userData.username,
        name: userData.firstName,
        surname: userData.lastName,
        age: userData.idade,
        objective: userData.motivation,
        password: userData.password,
        description: "",
        locationId: 0,
      },
      skills: [
        {
          userId: 0,
          category: "Música",
          instrument: userData.skill.label,
          genre: "",
          experience: 0,
        },
      ],
    };

    // Regista o utilizador
    await api.post("/Auth/register", payload);

    // Faz login automaticamente após o registo
    await handleLogin(userData.username, userData.password, navigate, setError, setShowError);

  } catch (error) {
    console.error("Erro no registo:", error);
    alert("Erro ao registar utilizador. Verifique os dados e tente novamente.");
  }
};

export async function GetUserByUsername(username) {
  try {
    const response = await api.get(`/Auth/username/${username}`);
    return response.data;
  } catch (error) {
    // Se der erro 404 ou 500, assume-se que o username não existe
    return null;
  }
}

export const GetSpecificUserInfo = async (userId, token) => {
  try {
    const res = await api.get(`/User/${userId}`, {
      headers: { Authorization: `Bearer ${token}` }
    });
    return res.data || {};
  } catch (err) {
    console.error("Erro ao obter dados do utilizador:", err);
    return {};
  }
};

export const GetStudioRating = async (studioId, token) => {
  try {
    const res = await api.get(`/Rating/studio/${studioId}`, {
      headers: { Authorization: `Bearer ${token}` }
    });
    return res.data || {};
  } catch (err) {
    console.error("Erro ao obter rating do estúdio:", err);
    return {};
  }
};

export const scheduleStudio = async (studioId, clientId, clientType, startDate, endDate, token) => {
  try {
    // Obter todos os bookings do estúdio
    const existingBookings = await GetStudioBookings(studioId, token);

    // Validar conflitos de horário
    const hasConflict = existingBookings.some((booking) => {
      const existingStart = new Date(booking.startDate);
      const existingEnd = new Date(booking.endDate);
      const newStart = new Date(startDate);
      const newEnd = new Date(endDate);

      return !booking.canceled && (
        (newStart >= existingStart && newStart < existingEnd) ||
        (newEnd > existingStart && newEnd <= existingEnd) ||
        (newStart <= existingStart && newEnd >= existingEnd)
      );
    });

    if (hasConflict) {
      alert("Já existe um booking para essas horas.");
      return;
    }

    const payload = {
      "entityId": studioId,
      "clientId": clientId,
      "entityType": "studio",
      "clientType": clientType,
      "startDate": startDate,
      "endDate": endDate,
      "canceled": false
    };

    // Fazer o POST do booking
    const response = await api.post("/Booking", payload, {
      headers: { Authorization: `Bearer ${token}` },
    });

    alert("Agendado com sucesso.");
    return response.data;
  } catch (error) {
    console.error("Erro ao agendar o estúdio:", error.response?.data || error.message);
    alert("Erro ao agendar o estúdio. Por favor, tente novamente.");
  }
};

export const submitRating = async (bookingId, ratingScore, comment, token) => {
  try {
    // Validação de entrada
    if (!bookingId || ratingScore < 0 || ratingScore > 5 || !comment.trim()) {
      alert("Os dados fornecidos para a avaliação são inválidos.");
      return;
    }

    // Montar o payload
    const payload = {
      "bookingId": bookingId,
      "ratingScore": ratingScore,
      "comment": comment
    };

    const response = await api.post("/Rating", payload, {
      headers: { Authorization: `Bearer ${token}` },
    });

    alert("Avaliação enviada com sucesso.");
    return response.data;
  } catch (error) {
    console.error("Erro ao enviar avaliação:", error.response?.data || error.message);
    alert("Erro ao enviar a avaliação. Por favor, tente novamente.");
  }
};

// Função para obter imagem de perfil por ID de utilizador
export const GetSpecificUserProfile = async (userId, token) => {
    const response = await api.get("/Media/list", {
        headers: { Authorization: token },
        params: {
        entityId: userId,
        entityType: "user-profilepic"
        }
    });

    return response.data.length > 0 ? response.data[0].id : 0;
};

export const editUserData = async (id, newUserData) => {
  const token = localStorage.getItem("authToken");
  const storedUserData = JSON.parse(localStorage.getItem("userData"));

  if (!token || !id) {
    throw new Error("ID ou token de autenticação não encontrado.");
  }

  if (!storedUserData) {
    throw new Error("Dados do utilizador não encontrados no localStorage.");
  }

  try {
    // Prepara os dados para o PUT: usa os valores do localStorage caso os novos sejam vazios ou iguais
    const requestBody = {
      username: newUserData.username || storedUserData.username,
      name: newUserData.firstName || storedUserData.name,
      surname: newUserData.lastName || storedUserData.surname,
      age: newUserData.age || storedUserData.age,
      objective: newUserData.motivation || storedUserData.objective,
      password: storedUserData.passwordHash,
      description: newUserData.description || storedUserData.description,
      locationId: storedUserData.locationId,
    };

    // Faz o PUT para atualizar os dados do utilizador
    await api.put(`/User/${id}`, requestBody, {
      headers: { Authorization: token },
    });

    // Obtém os dados atualizados do utilizador
    const updatedUser = await GetSpecificUserInfo(id, token);

    // Atualiza o localStorage com os dados atualizados
    localStorage.setItem("userData", JSON.stringify(updatedUser));

    return updatedUser; // Opcional, caso queiras manipular os dados atualizados após a chamada
  } catch (error) {
    console.error("Erro ao atualizar os dados do utilizador:", error.response?.data || error.message);
    throw new Error("Não foi possível atualizar os dados do utilizador.");
  }
};

export const GetSpecificBandProfilePic = async (bandId, token) => {
  const response = await api.get("/Media/list", {
    headers: { Authorization: token },
    params: {
      entityId: bandId,
      entityType: "band-profilepic"
    }
  });

  return response.data.length > 0 ? response.data[0].id : 0;
};

export const UploadOrUpdateUserProfilePic = async (userId, file, token) => {
  try {
    const existingMediaId = await GetSpecificUserProfile(userId, token);

    const formData = new FormData();
    formData.append("entityId", userId);
    formData.append("entityType", "user-profilepic");
    formData.append("mediaType", file.type);
    formData.append("file", file);

    if (existingMediaId !== 0) {
      // Atualiza imagem existente
      await api.put(`/Media/${existingMediaId}`, formData, {
        headers: {
          Authorization: `Bearer ${token}`,
          "Content-Type": "multipart/form-data",
        },
      });
    } else {
      // Faz upload de nova imagem
      await UploadMedia(formData, token);
    }

    const updatedMediaId = await GetSpecificUserProfile(userId, token);
    if (updatedMediaId && updatedMediaId !== 0) {
      localStorage.setItem("ProfilePicID", updatedMediaId);
    }

  } catch (error) {
    console.error("Erro ao carregar imagem de perfil:", error);
    throw error;
  }
};

export const UploadOrUpdateBandProfilePic = async (bandId, file, token) => {
  try {
    const existingMediaId = await GetSpecificBandProfilePic(bandId, token);

    const formData = new FormData();
    formData.append("entityId", bandId);
    formData.append("entityType", "band-profilepic");
    formData.append("mediaType", file.type);
    formData.append("file", file);

    if (existingMediaId !== 0) {
      await api.put(`/Media/${existingMediaId}`, formData, {
        headers: {
          Authorization: `Bearer ${token}`,
          "Content-Type": "multipart/form-data",
        },
      });
    } else {
      await UploadMedia(formData, token);
    }

  } catch (error) {
    console.error("Erro ao atualizar imagem de perfil da banda:", error);
    throw error;
  }
};

export const GetBandProfileImage = async (bandId, token) => {
  const response = await api.get("/Media/list", {
    headers: {
      Authorization: `Bearer ${token}`,
    },
    params: {
      entityId: bandId,
      entityType: "band-profilepic",
    },
  });

  return response.data.length > 0 ? response.data[0].id : 0;
};


export const GetSpecificBandInfo = async (bandId, token) => {
  const response = await api.get(`/Band/${bandId}`, 
  { 
    headers: { Authorization: token } 
  });
  return response.data;
}

export const GetSpecificBandMembers = async (bandId, token) => {
  const response = await api.get(`/BandMember/${bandId}`, {
    headers: { Authorization: token }
  });
  return response.data;
} 

export const GetSpecificUserBand = async (userId, token) => {
  const response = await api.get(`https://backstage.diogomarques.dev/user/${userId}`, {
    headers: { Authorization: token }
  });
  return response.data;
};


// Função para receber media de um user em especifico, retorna um array
export const GetSpecificUserMedia = async (userId, token) => {
    const response = await api.get("/Media/list", {
        headers: { Authorization: token },
        params: {
        entityId: userId,
        entityType: "user-media"
        }
    });

    return Array.isArray(response.data) ? response.data : [];
};

// Função para receber o banner de um event em especifico, retorna um array
export const GetSpecificEventBanner = async (eventId, token) => {
  const response = await api.get("/Media/list", {
      headers: { Authorization: token },
      params: {
      entityId: eventId,
      entityType: "event-banner"
      }
  });

  return Array.isArray(response.data) ? response.data : [];
};

export const GetSpecificStudioBanner = async (studioId, token) => {
  const response = await api.get("/Media/list", {
    headers: { Authorization: token },
    params: {
      entityId: studioId,
      entityType: "studio-banner",
    },
  });

  return response.data;
};

export const GetUserStudios = async (userId, token) => {
  const response = await api.get(`/Studio/user/${userId}`, {
    headers: { Authorization: token },
  });
  return response.data;
};

export const GetSpecificServiceBanner = async (serviceId, token) => {
  const response = await api.get("/Media/list", {
    headers: { Authorization: token },
    params: {
      entityId: serviceId,
      entityType: "service-banner", 
    },
  });

  return response.data;
};

  
//
export const GetUrlsFromMediaList = async (mediaList, token) => {
    const urls = await Promise.all(
        mediaList.map(async (item) => {
        const response = await api.get("/Media/url", {
            headers: { Authorization: token },
            params: { id: item.id },
        });

        const url = response.data?.url || "";
        const extension = url.split(".").pop().toLowerCase();
        const type = extension === "mp4" ? "video" : "image";

        return { src: url, type };
        })
    );

    return urls;
};

export const UploadMedia = async (formData, token) => {
    const response = await api.post("/Media/upload", formData, {
        headers: {
        Authorization: `Bearer ${token}`,
        "Content-Type": "multipart/form-data",
        },
    });

    return response.data;
};

export const GetLocationDetails = async (locationId, token) => {
  try {
    const response = await api.get(`/Location/${locationId}`, {
      headers: {
        Authorization: `${token}`,
      },
    });

    const { locality, municipality, street, district } = response.data;
    return { locality, municipality, street, district };
  } catch (error) {
    console.error("Erro ao recolher detalhes da localização:", error);
    throw error;
  }
};

export const GetEventProfileImage = async (eventId, token) => {
  const response = await api.get("/Media/list", {
    headers: {
      Authorization: `Bearer ${token}`,
    },
    params: {
      entityId: eventId,
      entityType: "Event-profilepic",
    },
  });

  return response.data.length > 0 ? response.data[0].id : 0;
};

export const GetEventsByLocality = async (locality, token) => {
  try {
    const response = await api.get("/Event", {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    const allEvents = response.data;
    const filteredEvents = [];

    for (const event of allEvents) {
      const locationData = await GetLocationDetails(event.locationId, token);

      if (locationData.locality === locality) {
        let bannerUrl = null;
        let profileImage = null;

        // Buscar banner do evento
        try {
          const mediaList = await GetSpecificEventBanner(event.id, token);
          if (mediaList.length > 0) {
            const urls = await GetUrlsFromMediaList(mediaList, token);
            bannerUrl = urls[0]?.src || null;
          }
        } catch (mediaError) {
          console.warn(`Erro ao buscar banner para o evento ${event.id}:`, mediaError);
        }

        // Buscar imagem de perfil do evento
        try {
          const profileMediaId = await GetEventProfileImage(event.id, token);
          if (profileMediaId !== 0) {
            const imageResponse = await api.get("/Media/url", {
              headers: { Authorization: token },
              params: { id: profileMediaId },
            });
            profileImage = imageResponse.data?.url || null;
          }
        } catch (imageError) {
          console.warn(`Erro ao buscar imagem de perfil do evento ${event.id}:`, imageError);
        }

        filteredEvents.push({
          ...event,
          banner: bannerUrl,
          image: profileImage,
        });
      }
    }

    return filteredEvents;
  } catch (error) {
    console.error("Erro ao obter eventos por localidade:", error);
    throw error;
  }
};


export const GetEventsByMunicipality = async (municipality, token) => {
  try {
    const response = await api.get("/Event", {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    const allEvents = response.data;
    const filteredEvents = [];

    for (const event of allEvents) {
      const locationData = await GetLocationDetails(event.locationId, token);

      if (locationData.municipality === municipality) {
        let bannerUrl = null;
        let profileImage = null;

        // Buscar banner do evento
        try {
          const mediaList = await GetSpecificEventBanner(event.id, token);
          if (mediaList.length > 0) {
            const urls = await GetUrlsFromMediaList(mediaList, token);
            bannerUrl = urls[0]?.src || null;
          }
        } catch (mediaError) {
          console.warn(`Erro ao buscar banner para o evento ${event.id}:`, mediaError);
        }

        // Buscar imagem de perfil do evento
        try {
          const profileMediaId = await GetEventProfileImage(event.id, token);
          if (profileMediaId !== 0) {
            const imageResponse = await api.get("/Media/url", {
              headers: { Authorization: token },
              params: { id: profileMediaId },
            });
            profileImage = imageResponse.data?.url || null;
          }
        } catch (imageError) {
          console.warn(`Erro ao buscar imagem de perfil do evento ${event.id}:`, imageError);
        }

        filteredEvents.push({
          ...event,
          banner: bannerUrl,
          image: profileImage,
        });
      }
    }

    return filteredEvents;
  } catch (error) {
    console.error("Erro ao obter eventos por município:", error);
    throw error;
  }
};


export const GetUsersByLocality = async (locality, token) => {
  try {
    const response = await api.get("/User", {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    const allUsers = response.data;
    const loggedUserId = JSON.parse(localStorage.getItem("userData"))?.id;

    const filteredUsers = [];

    for (const user of allUsers) {
      if (user.id === loggedUserId) continue;

      const locationData = await GetLocationDetails(user.locationId, token);

      if (locationData.locality === locality) {
        let profileImage = null;

        try {
          const profileMediaId = await GetSpecificUserProfile(user.id, token);
          if (profileMediaId !== 0) {
            const response = await api.get("/Media/url", {
              headers: { Authorization: token },
              params: { id: profileMediaId },
            });
            profileImage = response.data?.url || null;
          }
        } catch (err) {
          console.warn(`Erro ao buscar imagem de perfil para o user ${user.id}:`, err);
        }

        filteredUsers.push({
          ...user,
          image: profileImage,
        });
      }
    }

    return filteredUsers;
  } catch (error) {
    console.error("Erro ao obter users por localidade:", error);
    throw error;
  }
};

export const GetInstrumentCountByUsers = async (users, token) => {
  try {
    // 1. Vai buscar todas as skills da API
    const response = await api.get("/Skill", {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    const allSkills = response.data;

    // 2. Extrai os IDs dos utilizadores recebidos
    const userIds = users.map(user => user.id);

    // 3. Filtra as skills apenas dos utilizadores recebidos
    const filteredSkills = allSkills.filter(skill => userIds.includes(skill.userId));

    // 4. Conta os instrumentos
    const instrumentCountMap = {};

    for (const skill of filteredSkills) {
      const instrument = skill.instrument;

      if (instrumentCountMap[instrument]) {
        instrumentCountMap[instrument]++;
      } else {
        instrumentCountMap[instrument] = 1;
      }
    }

    // 5. Converte o objeto para um array de resultados
    const resultArray = Object.entries(instrumentCountMap).map(([instrument, count]) => ({
      instrument,
      count,
    }));

    return resultArray;

  } catch (error) {
    console.error("Erro ao contar instrumentos:", error);
    throw error;
  }
};

export const GetUsersByMunicipality = async (municipality, token) => {
  try {
    const response = await api.get("/User", {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    const allUsers = response.data;
    const loggedUserId = JSON.parse(localStorage.getItem("userData"))?.id;

    const filteredUsers = [];

    for (const user of allUsers) {
      if (user.id === loggedUserId) continue;

      const locationData = await GetLocationDetails(user.locationId, token);

      if (locationData.municipality === municipality) {
        let profileImage = null;

        try {
          const profileMediaId = await GetSpecificUserProfile(user.id, token);
          if (profileMediaId !== 0) {
            const response = await api.get("/Media/url", {
              headers: { Authorization: token },
              params: { id: profileMediaId },
            });
            profileImage = response.data?.url || null;
          }
        } catch (err) {
          console.warn(`Erro ao buscar imagem de perfil para o user ${user.id}:`, err);
        }

        filteredUsers.push({
          ...user,
          image: profileImage,
        });
      }
    }

    return filteredUsers;
  } catch (error) {
    console.error("Erro ao obter users por município:", error);
    throw error;
  }
};

export const GetStudiosByLocality = async (locality, token) => {
  try {
    const response = await api.get("/Studio", {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    const allStudios = response.data;
    const filteredStudios = [];

    for (const studio of allStudios) {
      const locationData = await GetLocationDetails(studio.locationId, token);

      if (locationData.locality === locality) {
        let bannerUrl = null;

        try {
          const mediaList = await GetSpecificStudioBanner(studio.id, token);

          if (mediaList.length > 0) {
            const urls = await GetUrlsFromMediaList(mediaList, token);
            bannerUrl = urls[0]?.src || null;
          }
        } catch (mediaError) {
          console.warn(`Erro ao buscar banner para o estúdio ${studio.id}:`, mediaError);
        }

        const bookings = await GetStudioBookings(studio.id, token);
        const ratings = await getStudioRatings(bookings, token);

        filteredStudios.push({
          ...studio,
          banner: bannerUrl,
          rating: ratings.rating,
          num_rating: ratings.num_rating,
        });
      }
    }

    return filteredStudios;
  } catch (error) {
    console.error("Erro ao obter estúdios por localidade:", error);
    throw error;
  }
};

export const GetStudioDetailsById = async (studioId, token) => {
  try {
    // Buscar os dados do estúdio pela rota Studio/{id}
    const response = await api.get(`/Studio/${studioId}`, {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    const studio = response.data;

    // Inicializar valores padrão
    let bannerUrl = null;
    let rating = null;
    let num_rating = null;

    // Buscar banner do estúdio
    try {
      const mediaList = await GetSpecificStudioBanner(studio.id, token);

      if (mediaList.length > 0) {
        const urls = await GetUrlsFromMediaList(mediaList, token);
        bannerUrl = urls[0]?.src || null;
      }
    } catch (mediaError) {
      console.warn(`Erro ao buscar banner para o estúdio ${studio.id}:`, mediaError);
    }

    // Buscar bookings e ratings do estúdio
    const bookings = await GetStudioBookings(studio.id, token);
    const ratings = await getStudioRatings(bookings, token);

    rating = ratings.rating;
    num_rating = ratings.num_rating;

    // Retornar os dados agregados
    return {
      ...studio,
      banner: bannerUrl,
      rating,
      num_rating,
    };
  } catch (error) {
    console.error(`Erro ao obter detalhes do estúdio com ID ${studioId}:`, error);
    throw error;
  }
};

export const BookingDecision = async (token, bookingId, cancel) => {
  if (!token || !bookingId) {
    throw new Error("ID da reserva ou token de autenticação não encontrado.");
  }

  try {
    await api.put(
      `/Booking/${bookingId}/decision?cancel=${cancel}`,
      null, // corpo da requisição vazio
      {
        headers: { Authorization: token },
      }
    );

    return { success: true };
  } catch (error) {
    console.error("Erro ao enviar decisão da reserva:", error.response?.data || error.message);
    throw new Error("Não foi possível enviar a decisão da reserva.");
  }
};

export const UpdateStudioDetails = async (token, studioId, type, priceCoverage, locationId, owner) => {
  if (!token || !studioId) {
    throw new Error("ID do estúdio ou token de autenticação não encontrado.");
  }

  try {
    const requestBody = {
      "type": type,
      "priceCoverage": priceCoverage,
      "locationId": locationId,
      "owner": owner,
    };

    await api.put(`/Studio/${studioId}`, requestBody, {
      headers: { Authorization: token },
    });

    return { success: true };
  } catch (error) {
    console.error("Erro ao atualizar detalhes do estúdio:", error.response?.data || error.message);
    throw new Error("Não foi possível atualizar os detalhes do estúdio.");
  }
};

export const GetStudiosByMunicipality = async (municipality, token) => {
  try {
    const response = await api.get("/Studio", {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    const allStudios = response.data;
    const filteredStudios = [];

    for (const studio of allStudios) {
      const locationData = await GetLocationDetails(studio.locationId, token);

      if (locationData.municipality === municipality) {
        let bannerUrl = null;

        try {
          const mediaList = await GetSpecificStudioBanner(studio.id, token);

          if (mediaList.length > 0) {
            const urls = await GetUrlsFromMediaList(mediaList, token);
            bannerUrl = urls[0]?.src || null;
          }
        } catch (mediaError) {
          console.warn(`Erro ao buscar banner para o estúdio ${studio.id}:`, mediaError);
        }

        const bookings = await GetStudioBookings(studio.id, token);
        const ratings = await getStudioRatings(bookings, token);

        filteredStudios.push({
          ...studio,
          banner: bannerUrl,
          rating: ratings.rating,
          num_rating: ratings.num_rating,
        });
      }
    }

    return filteredStudios;
  } catch (error) {
    console.error("Erro ao obter estúdios por município:", error);
    throw error;
  }
};

export const GetStudioBookings = async (studioId, token) => {
  try {
    const response = await api.get(`/Booking/studio/${studioId}`, {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });
    return response.data;
    
  } catch (error) {
    console.error("Erro ao obter bookings do estúdio:", error);
    throw error;
  }
};

export const getStudioRatings = async (bookings, token) => {
  let totalRating = 0;
  let numRatings = 0;

  for (const booking of bookings) {
    if (!booking.canceled) {
      try {
        const ratingResponse = await api.get(`/Rating/Booking/${booking.id}`, {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        });

        const ratingScore = ratingResponse.data.ratingScore;
        if (ratingScore) {
          totalRating += ratingScore;
          numRatings++;
        }
      } catch (ratingError) {
        console.warn(`Erro ao obter avaliação para o booking ${booking.id}:`, ratingError);
      }
    }
  }

  const averageRating = numRatings > 0 ? (totalRating / numRatings).toFixed(1) : 0;

  return {
    rating: parseFloat(averageRating),
    num_rating: numRatings,
  };
};

export const GetServicesByLocality = async (locality, token) => {
  try {
    const response = await api.get("/Service", {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    const allServices = response.data;
    const filteredServices = [];

    for (const service of allServices) {
      const userInfo = await GetSpecificUserInfo(service.owner, token);
      const locationData = await GetLocationDetails(userInfo.locationId, token);

      if (locationData.locality === locality) {
        let bannerUrl = null;

        try {
          const mediaList = await GetSpecificServiceBanner(service.id, token); 

          if (mediaList.length > 0) {
            const urls = await GetUrlsFromMediaList(mediaList, token);
            bannerUrl = urls[0]?.src || null;
          }
        } catch (mediaError) {
          console.warn(`Erro ao buscar banner para o serviço ${service.id}:`, mediaError);
        }

        const bookings = await GetServiceBookings(service.id, token);
        const ratings = await getServiceRatings(bookings, token);

        filteredServices.push({
          ...service,
          banner: bannerUrl,
          rating: ratings.rating,
          num_rating: ratings.num_rating,
        });
      }
    }

    return filteredServices;
  } catch (error) {
    console.error("Erro ao obter serviços por localidade:", error);
    throw error;
  }
};

export const GetServicesByMunicipality = async (municipality, token) => {
  try {
    const response = await api.get("/Service", {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    const allServices = response.data;
    const filteredServices = [];

    for (const service of allServices) {
      const userInfo = await GetSpecificUserInfo(service.owner, token);
      const locationData = await GetLocationDetails(userInfo.locationId, token);

      if (locationData.municipality === municipality) {
        let bannerUrl = null;

        try {
          const mediaList = await GetSpecificServiceBanner(service.id, token); // Chama a função de banner

          if (mediaList.length > 0) {
            const urls = await GetUrlsFromMediaList(mediaList, token);
            bannerUrl = urls[0]?.src || null;
          }
        } catch (mediaError) {
          console.warn(`Erro ao buscar banner para o serviço ${service.id}:`, mediaError);
        }

        const bookings = await GetServiceBookings(service.id, token);
        const ratings = await getServiceRatings(bookings, token);

        filteredServices.push({
          ...service,
          banner: bannerUrl,
          rating: ratings.rating,
          num_rating: ratings.num_rating,
        });
      }
    }

    return filteredServices;
  } catch (error) {
    console.error("Erro ao obter serviços por município:", error);
    throw error;
  }
};

export const GetServiceBookings = async (serviceId, token) => {
  try {
    const response = await api.get(`/Booking/service/${serviceId}`, {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    return response.data;
  } catch (error) {
    console.error("Erro ao obter bookings do serviço:", error);
    throw error;
  }
};

export const getServiceRatings = async (bookings, token) => {
  let totalRating = 0;
  let numRatings = 0;

  for (const booking of bookings) {
    if (!booking.canceled) {
      try {
        const ratingResponse = await api.get(`/Rating/Booking/${booking.id}`, {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        });

        const ratingScore = ratingResponse.data.ratingScore;
        if (ratingScore) {
          totalRating += ratingScore;
          numRatings++;
        }
      } catch (ratingError) {
        console.warn(`Erro ao obter avaliação para o booking ${booking.id}:`, ratingError);
      }
    }
  }

  const averageRating = numRatings > 0 ? (totalRating / numRatings).toFixed(1) : 0;

  return {
    rating: parseFloat(averageRating),
    num_rating: numRatings,
  };
};

export const GetBandsByLocality = async (locality, token) => {
  try {
    const response = await api.get("/Band", {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    const allBands = response.data;
    const filteredBands = [];

    for (const band of allBands) {
      try {
        const membersResponse = await api.get(`/BandMember/${band.id}`, {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        });

        const founderMember = membersResponse.data.find(m => m.founder);
        if (!founderMember) continue;

        const userResponse = await api.get(`/User/${founderMember.userId}`, {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        });

        const founder = userResponse.data;
        const locationData = await GetLocationDetails(founder.locationId, token);

        if (locationData.locality === locality) {
          let profileImage = null;

          try {
            const profileMediaId = await GetBandProfileImage(band.id, token);
            if (profileMediaId !== 0) {
              const imageResponse = await api.get("/Media/url", {
                headers: { Authorization: token },
                params: { id: profileMediaId },
              });
              profileImage = imageResponse.data?.url || null;
            }
          } catch (err) {
            console.warn(`Erro ao buscar imagem da banda ${band.id}:`, err);
          }

          filteredBands.push({
            ...band,
            image: profileImage,
          });
        }
      } catch (err) {
        console.warn(`Erro ao processar banda com ID ${band.id}:`, err);
      }
    }

    return filteredBands;
  } catch (error) {
    console.error("Erro ao obter bandas por localidade:", error);
    throw error;
  }
};

export const GetBandsByMunicipality = async (municipality, token) => {
  try {
    const response = await api.get("/Band", {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    const allBands = response.data;
    const filteredBands = [];

    for (const band of allBands) {
      try {
        const membersResponse = await api.get(`/BandMember/${band.id}`, {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        });

        const founderMember = membersResponse.data.find(m => m.founder);
        if (!founderMember) continue;

        const userResponse = await api.get(`/User/${founderMember.userId}`, {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        });

        const founder = userResponse.data;
        const locationData = await GetLocationDetails(founder.locationId, token);

        if (locationData.municipality === municipality) {
          let profileImage = null;

          try {
            const profileMediaId = await GetBandProfileImage(band.id, token);
            if (profileMediaId !== 0) {
              const imageResponse = await api.get("/Media/url", {
                headers: { Authorization: token },
                params: { id: profileMediaId },
              });
              profileImage = imageResponse.data?.url || null;
            }
          } catch (err) {
            console.warn(`Erro ao buscar imagem da banda ${band.id}:`, err);
          }

          filteredBands.push({
            ...band,
            image: profileImage,
          });
        }
      } catch (err) {
        console.warn(`Erro ao processar banda com ID ${band.id}:`, err);
      }
    }

    return filteredBands;
  } catch (error) {
    console.error("Erro ao obter bandas por município:", error);
    throw error;
  }
};

export const GetUserSkills = async (userId, token) => {
  try {
    const response = await api.get(`/Skill/user/${userId}`, {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    return Array.isArray(response.data) ? response.data : [];
  } catch (error) {
    console.error("Erro ao buscar skills do utilizador:", error.response?.data || error.message);

    if (error.message.includes("Network Error")) {
      console.warn("Possível erro CORS no endpoint /Skill/user/:id");
    }

    return [];
  }
};

export const GetSkillQualification = async (skillId, token) => {
  try {
    
    const response = await api.get("/Qualification", {
      headers: { Authorization: `Bearer ${token}` },
      params: { skillId: skillId },
    });
    
    
    // Verificar se a resposta contém algum dado
    if (response.data && response.data.length > 0) {
      // Verifica se alguma qualificação corresponde exatamente ao skillId fornecido
      const matchingQualification = response.data.find(q => q.skillId === skillId);
      
      if (matchingQualification) {
        return matchingQualification.company;
      } else {
        return null;
      }
    }
    
    console.log(`Nenhuma qualificação encontrada para skillId ${skillId}`);
    return null;
  } catch (error) {
    console.error("Erro ao buscar qualificação da skill:", error.response?.data || error.message);
    return null;
  }
};

export const GetSkillCertificate = async (skillId, token) => {
  try {
    // Buscar ID do media (certificado)
    const mediaList = await api.get("/Media/list", {
      headers: { Authorization: `Bearer ${token}` },
      params: {
        entityId: skillId,
        entityType: "qualification-certificate",
      },
    });

    if (mediaList.data && mediaList.data.length > 0) {
      const mediaId = mediaList.data[0].id;
      const mediaRes = await api.get("/Media/url", {
        headers: { Authorization: `Bearer ${token}` },
        params: { id: mediaId },
      });
      return mediaRes.data.url;
    }
    return null;
  } catch (error) {
    console.error("Erro ao buscar certificado da skill:", error.response?.data || error.message);
    return null;
  }
};

export const AddUserSkill = async (formData, token) => {
  try {
    const payload = {
      userId: formData.userId,
      category: formData.tipo,
      instrument: formData.instrumento || "",
      genre: formData.genero || "",
      experience: parseInt(formData.experiencia)
    };

    await api.post('/Skill', payload, {
      headers: { Authorization: `Bearer ${token}` },
    });

    const allSkillsRes = await api.get(`/Skill/user/${formData.userId}`, {
      headers: { Authorization: `Bearer ${token}` },
    });

    const skillList = allSkillsRes.data;
    const skillCreated = skillList.find(s =>
      s.category === payload.category &&
      s.instrument === payload.instrument &&
      s.genre === payload.genre &&
      s.experience === payload.experience
    );

    const skillId = skillCreated.id;

    if (formData.qualificacoes) {
      await api.post('/Qualification', {
        skillId: skillId,
        company: formData.qualificacoes
      }, {
        headers: { Authorization: `Bearer ${token}` },
      });
    }

    if (formData.certificado) {
      const mediaFormData = new FormData();
      mediaFormData.append("File", formData.certificado);
      mediaFormData.append("EntityId", skillId);
      mediaFormData.append("EntityType", "qualification-certificate");
      mediaFormData.append("MediaType", "image");

      await api.post("/Media/upload", mediaFormData, {
        headers: {
          Authorization: `Bearer ${token}`,
          "Content-Type": "multipart/form-data",
        },
      });
    }

    return { success: true, skillId };

  } catch (error) {
    const detailedMessage = error.response?.data?.message || error.message;
    console.error("Erro ao adicionar skill:", detailedMessage);
    throw new Error(`Erro ao adicionar skill: ${detailedMessage}`);
  }
};

export const GetUserEventParticipations = async (userId, token) => {
  try {
    const res = await api.get("/EventParticipant", {
      headers: { Authorization: `Bearer ${token}` }
    });
    return res.data || [];
  } catch (err) {
    console.error("Erro ao obter participações:", err);
    return [];
  }
};

export const GetAllEvents = async (token) => {
  try {
    const res = await api.get("/Event", {
      headers: { Authorization: `Bearer ${token}` }
    });
    return res.data || [];
  } catch (err) {
    console.error("Erro ao obter eventos:", err);
    return [];
  }
};

export const GetAllLocations = async (token) => {
  try {
    const res = await api.get("/Location", {
      headers: { Authorization: `Bearer ${token}` }
    });
    return res.data || [];
  } catch (err) {
    console.error("Erro ao obter localizações:", err);
    return [];
  }
};

export const GetUserEvents = async (userId, token) => {
  try {
    const res = await api.get(`/Event/user/${userId}`, {
      headers: { Authorization: `Bearer ${token}` },
      params: { userId: userId }
    });
    return res.data || [];
  } catch (err) {
    console.error("Erro ao obter eventos do usuário:", err);
    return [];
  }
};

export const GetEventBanner = async (eventId, token) => {
  try {
    // Buscar lista de media com entityType "event-banner"\
    const mediaList = await api.get("/Media/list", {
      headers: { Authorization: `Bearer ${token}` },
      params: {
        entityId: eventId,
        entityType: "event-profilepic",
      },
    });

    if (mediaList.data && mediaList.data.length > 0) {
      const mediaId = mediaList.data[0].id;
      const mediaRes = await api.get("/Media/url", {
        headers: { Authorization: `Bearer ${token}` },
        params: { id: mediaId },
      });
      return mediaRes.data.url;
    }

    return null;
  } catch (error) {
    console.error("Erro ao obter banner do evento:", error.response?.data || error.message);
    return null;
  }
};

export const UpdateEventParticipantVisibility = async (userId, eventId, isPublic, token) => {
  try {
    await api.put("/EventParticipant/visibility", {
      entityId: userId,
      eventId,
      public: isPublic
    }, {
      headers: { Authorization: `Bearer ${token}` }
    });
  } catch (err) {
    console.error("Erro ao atualizar visibilidade:", err);
  }
};


export const GetBandData = async (bandId, token) => {
  const [bandRes, membersRes, vacanciesRes, profileMediaRes, galleryMediaRes] = await Promise.all([
    api.get(`/Band/${bandId}`, { headers: { Authorization: token } }),
    api.get(`/BandMember/${bandId}`, { headers: { Authorization: token } }),
    api.get(`/BandVacancy/band/${bandId}`, { headers: { Authorization: token } }),
    api.get("/Media/list", {
      headers: { Authorization: token },
      params: { entityId: bandId, entityType: "band-profilepic" }
    }),
    api.get("/Media/list", {
      headers: { Authorization: token },
      params: { entityId: bandId, entityType: "band-gallery" }
    }),
  ]);

  const bandData = bandRes.data;
  const members = membersRes.data;
  const vacancies = vacanciesRes.data.map(vaga => ({
    ...vaga,
    category: vaga.category || vaga.instrument || "Música"
  }));

  let bandPicUrl = "";
  if (profileMediaRes.data.length > 0) {
    const res = await api.get("/Media/url", {
      headers: { Authorization: token },
      params: { id: profileMediaRes.data[0].id }
    });
    bandPicUrl = res.data?.url || "";
  }

  const galleryImages = await Promise.all(
    galleryMediaRes.data.map(async media => {
      const res = await api.get("/Media/url", {
        headers: { Authorization: token },
        params: { id: media.id }
      });
      return res.data;
    })
  );

  return { bandData, members, vacancies, bandPicUrl, galleryImages };
};

export const GetMemberDetails = async (members, token) => {
  return await Promise.all(
    members.map(async (member) => {
      const userRes = await api.get(`/user/${member.userId}`, {
        headers: { Authorization: token }
      });

      const mediaRes = await api.get("/Media/list", {
        headers: { Authorization: token },
        params: {
          entityId: userRes.data.id,
          entityType: "user-profilepic"
        }
      });

      let profilePicUrl = "";
      if (mediaRes.data.length > 0) {
        const urlRes = await api.get("/Media/url", {
          headers: { Authorization: token },
          params: { id: mediaRes.data[0].id }
        });
        profilePicUrl = urlRes.data.url;
      }

      return {
        ...userRes.data,
        founder: member.founder,
        profilePicUrl,
        category: member.category || "Música"
      };
    })
  );
};

// GET todas as candidaturas e filtra apenas as da vaga indicada
export const GetVacancyCandidates = async (vacancyId, token) => {
  try {
    const res = await api.get(`/VacancyCandidate`, {
      headers: { Authorization: `Bearer ${token}` },
    });

    const allCandidates = res.data || [];
    const filtered = allCandidates.filter(c => c.vacancyId === vacancyId && c.approved === false);

    const detailedCandidates = await Promise.all(
      filtered.map(async (c) => {
        const [userRes, skillsRes, mediaRes] = await Promise.all([
          api.get(`/User/${c.userId}`, { headers: { Authorization: `Bearer ${token}` } }),
          api.get(`/Skill/user/${c.userId}`, { headers: { Authorization: `Bearer ${token}` } }),
          api.get(`/Media/list`, {
            headers: { Authorization: `Bearer ${token}` },
            params: {
              entityId: c.userId,
              entityType: "user-profilepic",
            }
          })
        ]);

        let profilePic = null;
        if (mediaRes.data.length > 0) {
          const urlRes = await api.get(`/Media/url`, {
            headers: { Authorization: `Bearer ${token}` },
            params: { id: mediaRes.data[0].id }
          });
          profilePic = urlRes.data.url;
        }

        return {
          ...c,
          user: userRes.data,
          skills: skillsRes.data,
          profilePic
        };
      })
    );

    return detailedCandidates;
  } catch (error) {
    console.error("Erro ao buscar candidatos:", error);
    return [];
  }
};

// POST uma nova candidatura (user -> vacancy)
export const ApplyToVacancy = async (vacancyId, userId, token) => {
  await api.post(
    "/VacancyCandidate",
    { vacancyId, userId, approved: false },
    { headers: { Authorization: `Bearer ${token}` } }
  );
};

export const UpdateVacancyCandidate = async (vacancyId, userId, approved, token) => {
  const response = await api.put("/VacancyCandidate", 
    {
      vacancyId,
      userId,
      approved
    },
    {
      headers: {
        Authorization: `Bearer ${token}`,
      }
    }
  );
  return response.data;
};

export async function GetPrivateMessages(user1, user2) {
  try {
    const token = localStorage.getItem("authToken");
    const response = await api.get(`/Message/private/${user1}/${user2}`, {
      headers: {
        Authorization: token,
      },
    });
    return response.data;
  } catch (error) {
    console.error("Erro ao obter mensagens privadas:", error);
    return [];
  }
}

export const SendPrivateMessage = async (senderId, recipientId, content, token) => {
  try {
    const payload = {
      userId: senderId,
      userRecipient: recipientId,
      bandId: null,
      content: content,
    };

    await api.post("/Message", payload, {
      headers: {
        Authorization: token,
      },
    });
  } catch (error) {
    console.error("Erro ao enviar mensagem:", error);
    throw error;
  }
};
