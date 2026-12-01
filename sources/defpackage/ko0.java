package defpackage;

import androidx.lifecycle.ViewModel;
import java.lang.reflect.Constructor;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Modifier;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ko0 {
    public static final ko0 INSTANCE = new ko0();

    public static ViewModel a(Class cls) throws InvocationTargetException {
        try {
            Constructor declaredConstructor = cls.getDeclaredConstructor(null);
            if (!Modifier.isPublic(declaredConstructor.getModifiers())) {
                kq0.j(cls, "Cannot create an instance of ");
                return null;
            }
            try {
                Object objNewInstance = declaredConstructor.newInstance(null);
                objNewInstance.getClass();
                return (ViewModel) objNewInstance;
            } catch (IllegalAccessException e) {
                gi0.k("Cannot create an instance of ", cls, e);
                return null;
            } catch (InstantiationException e2) {
                gi0.k("Cannot create an instance of ", cls, e2);
                return null;
            }
        } catch (NoSuchMethodException e3) {
            gi0.k("Cannot create an instance of ", cls, e3);
            return null;
        }
    }
}
