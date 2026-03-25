// src/hooks/useOutsideClick.js
import { useEffect, useRef } from 'react';

const useOutsideClick = (ref, handler) => {
    // Зберігаємо handler у ref, щоб не перезапускати useEffect при кожній зміні функції
    const handlerRef = useRef(handler);

    useEffect(() => {
        handlerRef.current = handler;
    }, [handler]);

    useEffect(() => {
        const listener = (event) => {
            if (!ref.current || ref.current.contains(event.target)) {
                return;
            }
            handlerRef.current(event);
        };

        // Використовуємо 'click' для кращої сумісності з порталами
        document.addEventListener('click', listener, true); 

        return () => {
            document.removeEventListener('click', listener, true);
        };
    }, [ref]); // Тепер залежить тільки від ref
};

export default useOutsideClick;