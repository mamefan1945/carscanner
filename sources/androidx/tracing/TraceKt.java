package androidx.tracing;

import defpackage.d72;
import defpackage.f42;
import defpackage.my1;
import defpackage.qt;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class TraceKt {
    public static final <T> T trace(Function0<String> function0, Function0<? extends T> function1) throws Throwable {
        function0.getClass();
        function1.getClass();
        boolean zIsEnabled = Trace.isEnabled();
        if (zIsEnabled) {
            Trace.beginSection(function0.invoke());
        }
        try {
            return function1.invoke();
        } finally {
            if (zIsEnabled) {
                Trace.endSection();
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public static final <T> Object traceAsync(String str, int i, Function1<? super Continuation<? super T>, ? extends Object> function1, Continuation<? super T> continuation) {
        f42 f42Var;
        if (continuation instanceof f42) {
            f42Var = (f42) continuation;
            int i2 = f42Var.g;
            if ((i2 & Integer.MIN_VALUE) != 0) {
                f42Var.g = i2 - Integer.MIN_VALUE;
            } else {
                f42Var = new f42(continuation);
            }
        } else {
            f42Var = new f42(continuation);
        }
        Object objInvoke = f42Var.f;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i3 = f42Var.g;
        try {
            if (i3 == 0) {
                d72.y(objInvoke);
                Trace.beginAsyncSection(str, i);
                f42Var.d = str;
                f42Var.e = i;
                f42Var.g = 1;
                objInvoke = function1.invoke(f42Var);
                if (objInvoke == qtVar) {
                    return qtVar;
                }
            } else {
                if (i3 != 1) {
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                i = f42Var.e;
                str = f42Var.d;
                d72.y(objInvoke);
            }
            Trace.endAsyncSection(str, i);
            return objInvoke;
        } catch (Throwable th) {
            Trace.endAsyncSection(str, i);
            throw th;
        }
    }

    public static final <T> T trace(String str, Function0<? extends T> function0) {
        str.getClass();
        function0.getClass();
        Trace.beginSection(str);
        try {
            return function0.invoke();
        } finally {
            Trace.endSection();
        }
    }

    public static final <T> T traceAsync(Function0<String> function0, Function0<Integer> function1, Function0<? extends T> function2) {
        String strInvoke;
        int iIntValue;
        function0.getClass();
        function1.getClass();
        function2.getClass();
        if (Trace.isEnabled()) {
            strInvoke = function0.invoke();
            iIntValue = function1.invoke().intValue();
            Trace.beginAsyncSection(strInvoke, iIntValue);
        } else {
            strInvoke = null;
            iIntValue = 0;
        }
        try {
            return function2.invoke();
        } finally {
            if (strInvoke != null) {
                Trace.endAsyncSection(strInvoke, iIntValue);
            }
        }
    }
}
