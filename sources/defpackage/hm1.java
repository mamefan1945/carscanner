package defpackage;

import androidx.room.RoomDatabase;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hm1 extends b02 implements Function2 {
    public final /* synthetic */ byte e;
    public boolean f;
    public final /* synthetic */ RoomDatabase g;
    public final /* synthetic */ Function2 h;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ hm1(RoomDatabase roomDatabase, Function2 function2, Continuation continuation, byte b) {
        super(2, continuation);
        this.e = b;
        this.g = roomDatabase;
        this.h = function2;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        switch (this.e) {
            case 0:
                return new hm1(this.g, this.h, continuation, (byte) 0);
            default:
                return new hm1(this.g, this.h, continuation, (byte) 1);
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
        return ((hm1) e(coroutineScope, continuation)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        switch (this.e) {
            case 0:
                qt qtVar = qt.COROUTINE_SUSPENDED;
                boolean z = this.f;
                if (!z) {
                    d72.y(obj);
                    this.f = true;
                    Object objUseConnection = this.g.useConnection(true, this.h, this);
                    return objUseConnection == qtVar ? qtVar : objUseConnection;
                }
                if (z) {
                    d72.y(obj);
                    return obj;
                }
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            default:
                qt qtVar2 = qt.COROUTINE_SUSPENDED;
                boolean z2 = this.f;
                if (!z2) {
                    d72.y(obj);
                    this.f = true;
                    Object objUseConnection2 = this.g.useConnection(false, this.h, this);
                    return objUseConnection2 == qtVar2 ? qtVar2 : objUseConnection2;
                }
                if (z2) {
                    d72.y(obj);
                    return obj;
                }
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
        }
    }
}
