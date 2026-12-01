package kotlinx.coroutines.android;

import android.os.Build;
import android.os.Handler;
import android.os.Looper;
import android.view.Choreographer;
import defpackage.av0;
import defpackage.gj;
import defpackage.h2;
import defpackage.j7;
import defpackage.nh0;
import defpackage.pl0;
import defpackage.rl1;
import defpackage.uz;
import java.lang.reflect.InvocationTargetException;
import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class HandlerDispatcherKt {
    public static final HandlerDispatcher Main;
    private static volatile Choreographer choreographer;

    static {
        Object rl1Var;
        try {
            rl1Var = new nh0(a(Looper.getMainLooper()));
        } catch (Throwable th) {
            rl1Var = new rl1(th);
        }
        if (rl1Var instanceof rl1) {
            rl1Var = null;
        }
        Main = (HandlerDispatcher) rl1Var;
    }

    public static final Handler a(Looper looper) throws IllegalAccessException, InvocationTargetException {
        if (Build.VERSION.SDK_INT < 28) {
            try {
                return (Handler) Handler.class.getDeclaredConstructor(Looper.class, Handler.Callback.class, Boolean.TYPE).newInstance(looper, null, Boolean.TRUE);
            } catch (NoSuchMethodException unused) {
                return new Handler(looper);
            }
        }
        Object objInvoke = Handler.class.getDeclaredMethod("createAsync", Looper.class).invoke(null, looper);
        objInvoke.getClass();
        return (Handler) objInvoke;
    }

    public static final Object awaitFrame(Continuation<? super Long> continuation) {
        Choreographer choreographer2 = choreographer;
        if (choreographer2 != null) {
            gj gjVar = new gj(1, pl0.v(continuation));
            gjVar.v();
            choreographer2.postFrameCallback(new j7(gjVar, (byte) 1));
            return gjVar.u();
        }
        gj gjVar2 = new gj(1, pl0.v(continuation));
        gjVar2.v();
        if (Looper.myLooper() == Looper.getMainLooper()) {
            b(gjVar2);
        } else {
            uz uzVar = uz.INSTANCE;
            av0.dispatcher.dispatch(gjVar2.b, new h2(gjVar2, (byte) 10));
        }
        return gjVar2.u();
    }

    public static final void b(gj gjVar) {
        Choreographer choreographer2 = choreographer;
        if (choreographer2 == null) {
            choreographer2 = Choreographer.getInstance();
            choreographer2.getClass();
            choreographer = choreographer2;
        }
        choreographer2.postFrameCallback(new j7(gjVar, (byte) 1));
    }

    public static final HandlerDispatcher from(Handler handler, String str) {
        return new nh0(handler, str, false);
    }

    public static final HandlerDispatcher from(Handler handler) {
        return from(handler, null);
    }
}
