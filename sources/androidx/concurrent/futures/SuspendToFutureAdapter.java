package androidx.concurrent.futures;

import com.google.common.util.concurrent.ListenableFuture;
import defpackage.c02;
import defpackage.jm0;
import defpackage.km0;
import defpackage.pl0;
import defpackage.qm0;
import defpackage.qs;
import defpackage.qt;
import defpackage.r82;
import defpackage.sx;
import defpackage.tt;
import defpackage.tx;
import defpackage.uz;
import defpackage.vp1;
import defpackage.w82;
import defpackage.wq0;
import defpackage.ys;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.h;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class SuspendToFutureAdapter {
    public static final SuspendToFutureAdapter INSTANCE = new SuspendToFutureAdapter();
    public static final qs a = new qs();
    public static final r82 b = uz.b;

    private SuspendToFutureAdapter() {
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r3v0, types: [java.lang.Object, k, tx] */
    public final <T> ListenableFuture<T> launchFuture(CoroutineContext coroutineContext, boolean z, Function2<? super CoroutineScope, ? super Continuation<? super T>, ? extends Object> function2) throws Throwable {
        tt ttVar = z ? tt.UNDISPATCHED : tt.DEFAULT;
        CoroutineContext coroutineContextB = ys.b(a, coroutineContext);
        ttVar.getClass();
        ?? wq0Var = ttVar == tt.LAZY ? new wq0(coroutineContextB, function2) : new tx(coroutineContextB, true);
        wq0Var.b0(ttVar, wq0Var, function2);
        c02 c02Var = new c02(wq0Var);
        qm0 qm0Var = new qm0(1, wq0Var, sx.class, "await", "await(Lkotlin/coroutines/Continuation;)Ljava/lang/Object;", 0, (byte) 2);
        h hVar = h.INSTANCE;
        r82 r82Var = b;
        new vp1(pl0.v(r82Var == hVar ? new jm0(c02Var, qm0Var) : new km0(c02Var, r82Var, qm0Var)), qt.COROUTINE_SUSPENDED).resumeWith(w82.INSTANCE);
        return c02Var;
    }
}
