package androidx.tracing;

import android.os.Build;
import android.util.Log;
import defpackage.b42;
import defpackage.my1;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Trace {
    public static final Trace INSTANCE = new Trace();
    public static final int MAX_TRACE_LABEL_LENGTH = 127;
    public static long a;
    public static Method b;
    public static Method c;
    public static Method d;
    public static Method e;
    public static boolean f;

    private Trace() {
    }

    public static void a(String str, Exception exc) throws Throwable {
        if (exc instanceof InvocationTargetException) {
            Throwable cause = ((InvocationTargetException) exc).getCause();
            if (cause instanceof RuntimeException) {
                throw cause;
            }
            my1.m(cause);
            return;
        }
        Log.v("Trace", "Unable to call " + str + " via reflection", exc);
    }

    public static String b(String str) {
        String str2 = str.length() <= 127 ? str : null;
        return str2 == null ? str.substring(0, MAX_TRACE_LABEL_LENGTH) : str2;
    }

    public static final void beginAsyncSection(String str, int i) {
        str.getClass();
        if (Build.VERSION.SDK_INT >= 29) {
            b42 b42Var = b42.INSTANCE;
            INSTANCE.getClass();
            String strB = b(str);
            b42Var.getClass();
            b42.a(strB, i);
            return;
        }
        INSTANCE.getClass();
        String strB2 = b(str);
        try {
            Method method = c;
            if (method == null) {
                method = android.os.Trace.class.getMethod("asyncTraceBegin", Long.TYPE, String.class, Integer.TYPE);
                c = method;
            }
            if (method == null) {
                throw new IllegalArgumentException("Required value was null.");
            }
            method.invoke(null, Long.valueOf(a), strB2, Integer.valueOf(i));
        } catch (Exception e2) {
            a("asyncTraceBegin", e2);
        }
    }

    public static final void beginSection(String str) {
        str.getClass();
        INSTANCE.getClass();
        android.os.Trace.beginSection(b(str));
    }

    public static final void endAsyncSection(String str, int i) {
        str.getClass();
        if (Build.VERSION.SDK_INT >= 29) {
            b42 b42Var = b42.INSTANCE;
            INSTANCE.getClass();
            String strB = b(str);
            b42Var.getClass();
            b42.b(strB, i);
            return;
        }
        INSTANCE.getClass();
        String strB2 = b(str);
        try {
            Method method = d;
            if (method == null) {
                method = android.os.Trace.class.getMethod("asyncTraceEnd", Long.TYPE, String.class, Integer.TYPE);
                d = method;
            }
            if (method == null) {
                throw new IllegalArgumentException("Required value was null.");
            }
            method.invoke(null, Long.valueOf(a), strB2, Integer.valueOf(i));
        } catch (Exception e2) {
            a("asyncTraceEnd", e2);
        }
    }

    public static final void endSection() {
        android.os.Trace.endSection();
    }

    public static final void forceEnableAppTracing() throws Throwable {
        if (Build.VERSION.SDK_INT < 31) {
            try {
                if (f) {
                    return;
                }
                f = true;
                android.os.Trace.class.getMethod("setAppTracingAllowed", Boolean.TYPE).invoke(null, Boolean.TRUE);
            } catch (Exception e2) {
                INSTANCE.getClass();
                a("setAppTracingAllowed", e2);
            }
        }
    }

    public static final boolean isEnabled() throws Throwable {
        if (Build.VERSION.SDK_INT >= 29) {
            b42.INSTANCE.getClass();
            return b42.c();
        }
        INSTANCE.getClass();
        try {
            Method method = b;
            if (method == null) {
                a = android.os.Trace.class.getField("TRACE_TAG_APP").getLong(null);
                method = android.os.Trace.class.getMethod("isTagEnabled", Long.TYPE);
                b = method;
            }
            if (method == null) {
                throw new IllegalArgumentException("Required value was null.");
            }
            Object objInvoke = method.invoke(null, Long.valueOf(a));
            objInvoke.getClass();
            return ((Boolean) objInvoke).booleanValue();
        } catch (Exception e2) {
            a("isTagEnabled", e2);
            return false;
        }
    }

    public static final void setCounter(String str, int i) throws Throwable {
        str.getClass();
        if (Build.VERSION.SDK_INT >= 29) {
            b42 b42Var = b42.INSTANCE;
            INSTANCE.getClass();
            String strB = b(str);
            b42Var.getClass();
            b42.d(strB, i);
            return;
        }
        INSTANCE.getClass();
        String strB2 = b(str);
        try {
            Method method = e;
            if (method == null) {
                method = android.os.Trace.class.getMethod("traceCounter", Long.TYPE, String.class, Integer.TYPE);
                e = method;
            }
            if (method == null) {
                throw new IllegalArgumentException("Required value was null.");
            }
            method.invoke(null, Long.valueOf(a), strB2, Integer.valueOf(i));
        } catch (Exception e2) {
            a("traceCounter", e2);
        }
    }
}
