package defpackage;

import androidx.room.InvalidationTracker;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rm0 extends b02 implements Function2 {
    public final /* synthetic */ byte e;
    public boolean f;
    public final /* synthetic */ InvalidationTracker g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ rm0(InvalidationTracker invalidationTracker, Continuation continuation, byte b) {
        super(2, continuation);
        this.e = b;
        this.g = invalidationTracker;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        byte b = this.e;
        InvalidationTracker invalidationTracker = this.g;
        switch (b) {
            case 0:
                return new rm0(invalidationTracker, continuation, (byte) 0);
            default:
                return new rm0(invalidationTracker, continuation, (byte) 1);
        }
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        CoroutineScope coroutineScope = (CoroutineScope) obj;
        Continuation continuation = (Continuation) obj2;
        switch (this.e) {
            case 0:
                break;
        }
        return ((rm0) e(coroutineScope, continuation)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        byte b = this.e;
        InvalidationTracker invalidationTracker = this.g;
        switch (b) {
            case 0:
                qt qtVar = qt.COROUTINE_SUSPENDED;
                boolean z = this.f;
                if (!z) {
                    d72.y(obj);
                    pm0 pm0Var = invalidationTracker.g;
                    pm0 pm0Var2 = invalidationTracker.h;
                    this.f = true;
                    if (invalidationTracker.c.c(new String[0], pm0Var, pm0Var2, this) == qtVar) {
                        return qtVar;
                    }
                } else {
                    if (!z) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
            default:
                qt qtVar2 = qt.COROUTINE_SUSPENDED;
                boolean z2 = this.f;
                if (!z2) {
                    d72.y(obj);
                    this.f = true;
                    if (invalidationTracker.c(this) == qtVar2) {
                        return qtVar2;
                    }
                } else {
                    if (!z2) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
        }
    }
}
