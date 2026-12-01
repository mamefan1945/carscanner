package androidx.work.impl.constraints;

import androidx.work.Logger;
import defpackage.ae1;
import defpackage.b02;
import defpackage.d72;
import defpackage.my1;
import defpackage.qt;
import defpackage.w82;
import defpackage.wx;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c extends b02 implements Function2 {
    public boolean e;
    public final /* synthetic */ NetworkRequestConstraintController f;
    public final /* synthetic */ ae1 g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public c(NetworkRequestConstraintController networkRequestConstraintController, ae1 ae1Var, Continuation continuation) {
        super(2, continuation);
        this.f = networkRequestConstraintController;
        this.g = ae1Var;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        return new c(this.f, this.g, continuation);
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((c) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        long j = this.f.b;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        boolean z = this.e;
        if (!z) {
            d72.y(obj);
            this.e = true;
            if (wx.b(j, this) == qtVar) {
                return qtVar;
            }
        } else {
            if (!z) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            d72.y(obj);
        }
        Logger.get().debug(WorkConstraintsTrackerKt.a, "NetworkRequestConstraintController didn't receive neither onCapabilitiesChanged/onLost callback, sending `ConstraintsNotMet` after " + j + " ms");
        this.g.j(new ConstraintsState.ConstraintsNotMet(7));
        return w82.INSTANCE;
    }
}
