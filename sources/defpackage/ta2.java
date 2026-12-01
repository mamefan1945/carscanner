package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ta2 {
    public final qv1 a;
    public final qv1 b;
    public final qv1 c;

    public ta2(qv1 qv1Var, qv1 qv1Var2, qv1 qv1Var3) {
        this.a = qv1Var;
        this.b = qv1Var2;
        this.c = qv1Var3;
    }

    public abstract ua2 a();

    public final Class b(Class cls) throws ClassNotFoundException {
        String name = cls.getName();
        qv1 qv1Var = this.c;
        Class cls2 = (Class) qv1Var.get(name);
        if (cls2 != null) {
            return cls2;
        }
        Class<?> cls3 = Class.forName(cls.getPackage().getName() + "." + cls.getSimpleName() + "Parcelizer", false, cls.getClassLoader());
        qv1Var.put(cls.getName(), cls3);
        return cls3;
    }

    public final Method c(String str) throws NoSuchMethodException {
        qv1 qv1Var = this.a;
        Method method = (Method) qv1Var.get(str);
        if (method != null) {
            return method;
        }
        Method declaredMethod = Class.forName(str, false, ta2.class.getClassLoader()).getDeclaredMethod("read", ta2.class);
        qv1Var.put(str, declaredMethod);
        return declaredMethod;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final Method d(Class cls) throws NoSuchMethodException {
        String name = cls.getName();
        qv1 qv1Var = this.b;
        Method method = (Method) qv1Var.get(name);
        if (method != null) {
            return method;
        }
        Method declaredMethod = b(cls).getDeclaredMethod("write", cls, ta2.class);
        qv1Var.put(cls.getName(), declaredMethod);
        return declaredMethod;
    }

    public abstract boolean e(int i);

    public final int f(int i, int i2) {
        return !e(i2) ? i : ((ua2) this).e.readInt();
    }

    public final Parcelable g(Parcelable parcelable, int i) {
        if (!e(i)) {
            return parcelable;
        }
        return ((ua2) this).e.readParcelable(ua2.class.getClassLoader());
    }

    public final va2 h() {
        String string = ((ua2) this).e.readString();
        if (string == null) {
            return null;
        }
        try {
            return (va2) c(string).invoke(null, a());
        } catch (ClassNotFoundException e) {
            my1.m(e);
            return null;
        } catch (IllegalAccessException e2) {
            my1.m(e2);
            return null;
        } catch (NoSuchMethodException e3) {
            my1.m(e3);
            return null;
        } catch (InvocationTargetException e4) {
            Throwable cause = e4.getCause();
            if (cause instanceof RuntimeException) {
                throw ((RuntimeException) cause);
            }
            if (cause instanceof Error) {
                throw ((Error) cause);
            }
            my1.m(e4);
            return null;
        }
    }

    public abstract void i(int i);

    public final void j(int i, int i2) {
        i(i2);
        ((ua2) this).e.writeInt(i);
    }

    public final void k(Parcelable parcelable, int i) {
        i(i);
        ((ua2) this).e.writeParcelable(parcelable, 0);
    }

    public final void l(va2 va2Var) {
        if (va2Var == null) {
            ((ua2) this).e.writeString(null);
            return;
        }
        try {
            ((ua2) this).e.writeString(b(va2Var.getClass()).getName());
            ua2 ua2VarA = a();
            try {
                d(va2Var.getClass()).invoke(null, va2Var, ua2VarA);
                Parcel parcel = ua2VarA.e;
                int i = ua2VarA.i;
                if (i >= 0) {
                    int i2 = ua2VarA.d.get(i);
                    int iDataPosition = parcel.dataPosition();
                    parcel.setDataPosition(i2);
                    parcel.writeInt(iDataPosition - i2);
                    parcel.setDataPosition(iDataPosition);
                }
            } catch (ClassNotFoundException e) {
                my1.m(e);
            } catch (IllegalAccessException e2) {
                my1.m(e2);
            } catch (NoSuchMethodException e3) {
                my1.m(e3);
            } catch (InvocationTargetException e4) {
                Throwable cause = e4.getCause();
                if (cause instanceof RuntimeException) {
                    throw ((RuntimeException) cause);
                }
                if (cause instanceof Error) {
                    throw ((Error) cause);
                }
                my1.m(e4);
            }
        } catch (ClassNotFoundException e5) {
            oc1.g(va2Var.getClass().getSimpleName().concat(" does not have a Parcelizer"), e5);
        }
    }
}
