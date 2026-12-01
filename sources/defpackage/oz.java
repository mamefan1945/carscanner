package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class oz extends rz implements rt, Continuation {
    public static final /* synthetic */ long a = qb.a.objectFieldOffset(oz.class.getDeclaredField("_reusableCancellableContinuation$volatile"));
    private volatile /* synthetic */ Object _reusableCancellableContinuation$volatile;
    public Object _state;
    public final Continuation<Object> continuation;
    public final Object countOrElement;
    public final at dispatcher;

    public oz(at atVar, ss ssVar) {
        super(-1);
        this.dispatcher = atVar;
        this.continuation = ssVar;
        this._state = pz.a;
        this.countOrElement = b22.b(ssVar.getContext());
    }

    @Override // defpackage.rt
    public final rt b() {
        Continuation<Object> continuation = this.continuation;
        if (continuation instanceof rt) {
            return (rt) continuation;
        }
        return null;
    }

    @Override // kotlin.coroutines.Continuation
    public final CoroutineContext getContext() {
        return this.continuation.getContext();
    }

    @Override // defpackage.rz
    public final Object l() {
        Object obj = this._state;
        this._state = pz.a;
        return obj;
    }

    @Override // kotlin.coroutines.Continuation
    public final void resumeWith(Object obj) {
        Throwable thA = sl1.a(obj);
        Object spVar = thA == null ? obj : new sp(thA, false);
        if (pz.c(this.dispatcher, this.continuation.getContext())) {
            this._state = spVar;
            this.resumeMode = 0;
            pz.b(this.dispatcher, this.continuation.getContext(), this);
            return;
        }
        d22.INSTANCE.getClass();
        m60 m60VarA = d22.a();
        if (m60VarA.b >= 4294967296L) {
            this._state = spVar;
            this.resumeMode = 0;
            m60VarA.J(this);
            return;
        }
        m60VarA.K(true);
        try {
            CoroutineContext context = this.continuation.getContext();
            Object objC = b22.c(context, this.countOrElement);
            try {
                this.continuation.resumeWith(obj);
                b22.a(context, objC);
                while (m60VarA.M()) {
                }
            } catch (Throwable th) {
                b22.a(context, objC);
                throw th;
            }
        } catch (Throwable th2) {
            try {
                k(th2);
            } finally {
                m60VarA.I(true);
            }
        }
    }

    public final String toString() {
        return "DispatchedContinuation[" + this.dispatcher + ", " + gw.s(this.continuation) + ']';
    }

    @Override // defpackage.rz
    public final Continuation e() {
        return this;
    }
}
