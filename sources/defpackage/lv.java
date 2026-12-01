package defpackage;

import androidx.room.RoomDatabase;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lv extends b02 implements Function2 {
    public final /* synthetic */ byte e = 0;
    public boolean f;
    public final /* synthetic */ RoomDatabase g;
    public final /* synthetic */ boolean h;
    public final /* synthetic */ boolean i;
    public final /* synthetic */ Function1 j;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public lv(RoomDatabase roomDatabase, boolean z, boolean z2, Function1 function1, Continuation continuation) {
        super(2, continuation);
        this.g = roomDatabase;
        this.h = z;
        this.i = z2;
        this.j = function1;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        switch (this.e) {
            case 0:
                return new lv(this.g, this.h, this.i, this.j, continuation);
            default:
                return new lv(continuation, this.g, this.h, this.i, this.j);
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
        return ((lv) e(coroutineScope, continuation)).k(w82.INSTANCE);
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
                RoomDatabase roomDatabase = this.g;
                boolean z2 = !(roomDatabase.inCompatibilityMode() && roomDatabase.inTransaction()) && this.h;
                boolean z3 = this.i;
                kv kvVar = new kv(roomDatabase, z2, z3, this.j, null);
                this.f = true;
                Object objUseConnection = roomDatabase.useConnection(z3, kvVar, this);
                return objUseConnection == qtVar ? qtVar : objUseConnection;
            default:
                qt qtVar2 = qt.COROUTINE_SUSPENDED;
                boolean z4 = this.f;
                if (z4) {
                    if (z4) {
                        d72.y(obj);
                        return obj;
                    }
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                d72.y(obj);
                Function1 function1 = this.j;
                RoomDatabase roomDatabase2 = this.g;
                boolean z5 = this.i;
                boolean z6 = this.h;
                tv tvVar = new tv(roomDatabase2, z5, z6, function1, null);
                this.f = true;
                Object objUseConnection2 = roomDatabase2.useConnection(z6, tvVar, this);
                return objUseConnection2 == qtVar2 ? qtVar2 : objUseConnection2;
        }
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public lv(Continuation continuation, RoomDatabase roomDatabase, boolean z, boolean z2, Function1 function1) {
        super(2, continuation);
        this.g = roomDatabase;
        this.h = z;
        this.i = z2;
        this.j = function1;
    }
}
