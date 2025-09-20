import React from "react";
import BandMemberCard from "./BandMemberCard";
import BandGallery from "./BandGallery";
import pessoa from '../assets/pessoa.png';


function BandDescription({ bandData, members, vacancies, onVacancyClick, getInstrumentEmoji, isOwner, onOpenVacancyModal, isBandMember }) {
  return (
    <div>
      <div className="Band-profile-Title">
        <p>{bandData.name} * {bandData.genre || "Estilo desconhecido"}</p>
      </div>

      <div className="band-profile-description">
        <p className="band-profile-text">
          {bandData.description || "Sem descrição ainda..."}
        </p>

        <hr className="separator" />

        {/* Membros da banda */}
        <div className="band-profile-members-container">
          {members.length > 0 ? (
            members.map((member, index) => (
              <BandMemberCard
                key={index}
                name={member.name}
                surname={member.surname}
                age={member.age}
                profilePicUrl={member.profilePicUrl}
                isFounder={member.founder}
                onClick={() => window.location.href = `/profile/${member.id}`}
                icon="🎶"
              />
            ))
          ) : (
            <p>Esta banda ainda não tem membros.</p>
          )}
        </div>

        {/* Vagas */}
        {isOwner && (
          <button className="add-vacancy-button" onClick={() => onOpenVacancyModal(true)}>
            +
          </button>
        )}
        {vacancies.length > 0 && (
          <>
            <h4 className="band-profile-members-subtitle">Vagas:</h4>
            <div className="band-profile-members-container">
              {vacancies.map((vacancy, index) => (
                <BandMemberCard
                  key={index}
                  name={vacancy.category}
                  surname={''}
                  age={vacancy.experience}
                  profilePicUrl={pessoa}
                  isFounder={false}
                  isVacancy={true}
                  onClick={() => {
                    if (isOwner) {
                      // Dono da banda pode abrir o modal de gestão
                      onVacancyClick(vacancy);
                    } else if (!isBandMember) {
                      // Utilizadores externos podem candidatar-se
                      onVacancyClick(vacancy);
                    }
                    // Membros normais não fazem nada
                  }}
                  icon={getInstrumentEmoji(vacancy.instrument, vacancy.category)}
                />
              ))}
            </div>
          </>
        )}


        {/* Galeria */}
        <BandGallery images={bandData.galleryImages} bandName={bandData.name} />
      </div>
    </div>
  );
}

export default BandDescription;
