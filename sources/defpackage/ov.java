package defpackage;

import androidx.room.TransactionScope;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ov extends b02 implements Function2 {
    public final /* synthetic */ byte e;
    public boolean f;
    public /* synthetic */ Object g;
    public final /* synthetic */ Function1 h;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ ov(Continuation continuation, Function1 function1, byte b) {
        super(2, continuation);
        this.e = b;
        this.h = function1;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        switch (this.e) {
            case 0:
                ov ovVar = new ov(continuation, this.h, (byte) 0);
                ovVar.g = obj;
                return ovVar;
            default:
                ov ovVar2 = new ov(continuation, this.h, (byte) 1);
                ovVar2.g = obj;
                return ovVar2;
        }
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        TransactionScope transactionScope = (TransactionScope) obj;
        Continuation continuation = (Continuation) obj2;
        switch (this.e) {
            case 0:
                break;
        }
        return ((ov) e(transactionScope, continuation)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        switch (this.e) {
            case 0:
                qt qtVar = qt.COROUTINE_SUSPENDED;
                boolean z = this.f;
                if (z) {
                    if (z) {
                        d72.y(obj);
                        return obj;
                    }
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                d72.y(obj);
                this.f = true;
                Object objInvoke = this.h.invoke(this);
                return objInvoke == qtVar ? qtVar : objInvoke;
            default:
                qt qtVar2 = qt.COROUTINE_SUSPENDED;
                boolean z2 = this.f;
                if (z2) {
                    if (z2) {
                        d72.y(obj);
                        return obj;
                    }
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                d72.y(obj);
                this.f = true;
                Object objInvoke2 = this.h.invoke(this);
                return objInvoke2 == qtVar2 ? qtVar2 : objInvoke2;
        }
    }
}
