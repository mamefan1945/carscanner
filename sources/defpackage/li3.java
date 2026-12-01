package defpackage;

import android.util.Log;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class li3 {
    protected static final ob3 zzb;

    static {
        new gy2((byte) 10);
        zzb = new ob3();
    }

    public static String a(String str) {
        StackTraceElement[] stackTrace = Thread.currentThread().getStackTrace();
        if (stackTrace.length < 4) {
            return str;
        }
        return str + " @" + stackTrace[3].getLineNumber();
    }

    public static void b(String str) {
        if (h(3)) {
            if (str.length() <= 4000) {
                Log.d("Ads", str);
                return;
            }
            zzb.getClass();
            byte b = 1;
            o53 o53Var = new o53(str, b);
            while (o53Var.hasNext()) {
                String str2 = (String) o53Var.next();
                if (b != 0) {
                    Log.d("Ads", str2);
                } else {
                    Log.d("Ads-cont", str2);
                }
                b = 0;
            }
        }
    }

    public static void c(String str) {
        if (h(6)) {
            if (str.length() <= 4000) {
                Log.e("Ads", str);
                return;
            }
            zzb.getClass();
            byte b = 1;
            o53 o53Var = new o53(str, b);
            while (o53Var.hasNext()) {
                String str2 = (String) o53Var.next();
                if (b != 0) {
                    Log.e("Ads", str2);
                } else {
                    Log.e("Ads-cont", str2);
                }
                b = 0;
            }
        }
    }

    public static void d(String str, Throwable th) {
        if (h(6)) {
            Log.e("Ads", str, th);
        }
    }

    public static void e(String str) {
        if (h(5)) {
            if (str == null || str.length() <= 4000) {
                Log.w("Ads", str);
                return;
            }
            zzb.getClass();
            byte b = 1;
            o53 o53Var = new o53(str, b);
            while (o53Var.hasNext()) {
                String str2 = (String) o53Var.next();
                if (b != 0) {
                    Log.w("Ads", str2);
                } else {
                    Log.w("Ads-cont", str2);
                }
                b = 0;
            }
        }
    }

    public static void f(String str, Throwable th) {
        if (h(5)) {
            Log.w("Ads", str, th);
        }
    }

    public static void g(String str, Exception exc) {
        if (h(5)) {
            if (exc != null) {
                f(a(str), exc);
            } else {
                e(a(str));
            }
        }
    }

    public static boolean h(int i) {
        return i >= 5 || Log.isLoggable("Ads", i);
    }
}
