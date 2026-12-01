package defpackage;

import android.content.ContentResolver;
import android.content.Context;
import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import android.provider.Settings;
import android.text.TextUtils;
import androidx.concurrent.futures.AbstractResolvableFuture;
import java.io.Closeable;
import java.lang.reflect.Array;
import java.lang.reflect.Method;
import java.math.BigInteger;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.ArrayList;
import java.util.concurrent.Executor;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class y23 {
    public static String a;
    public static final Object b = new Object();
    public static Method c;
    public static boolean d;

    public static String a(int i, int i2, String str) {
        if (i < 0) {
            return nr2.h("%s (%s) must not be negative", str, Integer.valueOf(i));
        }
        if (i2 >= 0) {
            return nr2.h("%s (%s) must not be greater than size (%s)", str, Integer.valueOf(i), Integer.valueOf(i2));
        }
        jj1.h(b2.j(i2, "negative size: "));
        return null;
    }

    public static void e(int i, int i2) {
        String strH;
        if (i < 0 || i >= i2) {
            if (i < 0) {
                strH = nr2.h("%s (%s) must not be negative", "index", Integer.valueOf(i));
            } else {
                if (i2 < 0) {
                    jj1.h(b2.j(i2, "negative size: "));
                    return;
                }
                strH = nr2.h("%s (%s) must be less than size (%s)", "index", Integer.valueOf(i), Integer.valueOf(i2));
            }
            throw new IndexOutOfBoundsException(strH);
        }
    }

    public static void f(int i, int i2) {
        if (i < 0 || i > i2) {
            v20.h(a(i, i2, "index"));
        }
    }

    public static void g(int i, int i2, int i3) {
        String strA;
        if (i < 0 || i2 < i || i2 > i3) {
            if (i < 0 || i > i3) {
                strA = a(i, i3, "start index");
            } else {
                strA = (i2 < 0 || i2 > i3) ? a(i2, i3, "end index") : nr2.h("end index (%s) must not be less than start index (%s)", Integer.valueOf(i2), Integer.valueOf(i));
            }
            throw new IndexOutOfBoundsException(strA);
        }
    }

    public static float h(float f, float f2, float f3) {
        if (f < f2) {
            return f2;
        }
        return f > f3 ? f3 : f;
    }

    public static int i(int i, int i2, int i3) {
        if (i < i2) {
            return i2;
        }
        return i > i3 ? i3 : i;
    }

    public static final void j(Closeable closeable, Throwable th) {
        if (closeable != null) {
            if (th == null) {
                closeable.close();
                return;
            }
            try {
                closeable.close();
            } catch (Throwable th2) {
                e03.a(th, th2);
            }
        }
    }

    public static final at k(Executor executor) {
        at atVar;
        tz tzVar = executor instanceof tz ? (tz) executor : null;
        return (tzVar == null || (atVar = tzVar.dispatcher) == null) ? new g70(executor) : atVar;
    }

    public static final js1 l(Object obj) {
        if (obj != im0.a) {
            return (js1) obj;
        }
        my1.k("Does not contain segment");
        return null;
    }

    public static final boolean m(Object obj) {
        return obj == im0.a;
    }

    public static final Object p(long j, t2 t2Var, tb1 tb1Var) {
        long j2;
        p10 p10Var = q10.Companion;
        boolean z = j > 0;
        if (z) {
            long jI = q10.i(j, t10.e(999999L, v10.NANOSECONDS));
            j2 = ((((int) jI) & 1) != 1 || q10.h(jI)) ? q10.j(jI, v10.MILLISECONDS) : jI >> 1;
        } else {
            if (z) {
                throw new tp();
            }
            j2 = 0;
        }
        if (j2 <= 0) {
            throw new v22("Timed out immediately", null);
        }
        w22 w22Var = new w22(j2, tb1Var);
        in0.c(w22Var, true, new c00(wx.c(w22Var.uCont.getContext()).invokeOnTimeout(w22Var.time, w22Var, w22Var.c)));
        return vo.p(w22Var, false, w22Var, t2Var);
    }

    public static void q(Parcel parcel, Parcelable parcelable) {
        if (parcelable == null) {
            parcel.writeInt(0);
        } else {
            parcel.writeInt(1);
            parcelable.writeToParcel(parcel, 0);
        }
    }

    public static synchronized String r(Context context) {
        String str;
        String str2;
        try {
            str = a;
            if (str == null) {
                ContentResolver contentResolver = context.getContentResolver();
                String string = contentResolver == null ? null : Settings.Secure.getString(contentResolver, "android_id");
                if (string == null || gw.w()) {
                    string = "emulator";
                }
                int i = 0;
                while (true) {
                    if (i < 3) {
                        try {
                            MessageDigest messageDigest = MessageDigest.getInstance("MD5");
                            messageDigest.update(string.getBytes());
                            str2 = String.format("%032X", new BigInteger(1, messageDigest.digest()));
                            break;
                        } catch (ArithmeticException unused) {
                            str2 = "";
                            break;
                        } catch (NoSuchAlgorithmException unused2) {
                            i++;
                        }
                    }
                    str2 = "";
                    break;
                }
                str = str2;
                a = str;
            }
        } catch (Throwable th) {
            throw th;
        }
        return str;
    }

    public static boolean s(Bundle bundle, Bundle bundle2) {
        if (bundle != null && bundle2 != null) {
            if (bundle.size() != bundle2.size()) {
                return false;
            }
            for (String str : bundle.keySet()) {
                if (!bundle2.containsKey(str)) {
                    return false;
                }
                Object obj = bundle.get(str);
                Object obj2 = bundle2.get(str);
                if (obj == null || obj2 == null) {
                    bundle2 = obj2;
                    bundle = obj;
                } else if (obj instanceof Bundle) {
                    if (!(obj2 instanceof Bundle) || !s((Bundle) obj, (Bundle) obj2)) {
                        return false;
                    }
                } else if (obj.getClass().isArray()) {
                    int length = Array.getLength(obj);
                    if (!obj2.getClass().isArray() || length != Array.getLength(obj2)) {
                        return false;
                    }
                    for (int i = 0; i < length; i++) {
                        if (!d72.i(Array.get(obj, i), Array.get(obj2, i))) {
                            return false;
                        }
                    }
                } else if (!obj.equals(obj2)) {
                    return false;
                }
            }
            return true;
        }
        return bundle == null && bundle2 == null;
    }

    public static /* synthetic */ boolean t(Unsafe unsafe, p13 p13Var, long j, Object obj, Object obj2) {
        while (!unsafe.compareAndSwapObject(p13Var, j, obj, obj2)) {
            if (unsafe.getObject(p13Var, j) != obj && unsafe.getObject(p13Var, j) != obj) {
                return false;
            }
        }
        return true;
    }

    public static void u(ArrayList arrayList, qs2 qs2Var) {
        String str = (String) qs2Var.b();
        if (TextUtils.isEmpty(str)) {
            return;
        }
        arrayList.add(str);
    }

    public boolean b(AbstractResolvableFuture abstractResolvableFuture, f0 f0Var, f0 f0Var2) {
        synchronized (abstractResolvableFuture) {
            try {
                if (abstractResolvableFuture.b != f0Var) {
                    return false;
                }
                abstractResolvableFuture.b = f0Var2;
                return true;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public boolean c(AbstractResolvableFuture abstractResolvableFuture, Object obj, Object obj2) {
        synchronized (abstractResolvableFuture) {
            try {
                if (abstractResolvableFuture.a != obj) {
                    return false;
                }
                abstractResolvableFuture.a = obj2;
                return true;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public boolean d(AbstractResolvableFuture abstractResolvableFuture, j0 j0Var, j0 j0Var2) {
        synchronized (abstractResolvableFuture) {
            try {
                if (abstractResolvableFuture.c != j0Var) {
                    return false;
                }
                abstractResolvableFuture.c = j0Var2;
                return true;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public void n(j0 j0Var, j0 j0Var2) {
        j0Var.b = j0Var2;
    }

    public void o(j0 j0Var, Thread thread) {
        j0Var.a = thread;
    }
}
