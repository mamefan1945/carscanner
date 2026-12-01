package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class mx1 {
    public static final /* synthetic */ int a = 0;

    static {
        Object rl1Var;
        Object rl1Var2;
        Exception exc = new Exception();
        String simpleName = aj2.class.getSimpleName();
        StackTraceElement stackTraceElement = exc.getStackTrace()[0];
        new StackTraceElement("_COROUTINE.".concat(simpleName), "_", stackTraceElement.getFileName(), stackTraceElement.getLineNumber());
        try {
            rl1Var = je.class.getCanonicalName();
        } catch (Throwable th) {
            rl1Var = new rl1(th);
        }
        if (sl1.a(rl1Var) != null) {
            rl1Var = "kotlin.coroutines.jvm.internal.BaseContinuationImpl";
        }
        try {
            rl1Var2 = mx1.class.getCanonicalName();
        } catch (Throwable th2) {
            rl1Var2 = new rl1(th2);
        }
        if (sl1.a(rl1Var2) != null) {
            rl1Var2 = "kotlinx.coroutines.internal.StackTraceRecoveryKt";
        }
    }
}
