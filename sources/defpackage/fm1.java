package defpackage;

import androidx.room.RoomDatabase;
import androidx.room.r;
import androidx.room.s;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fm1 extends b02 implements Function2 {
    public boolean e;
    public final /* synthetic */ RoomDatabase f;
    public final /* synthetic */ boolean g;
    public final /* synthetic */ String[] h;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public fm1(RoomDatabase roomDatabase, boolean z, String[] strArr, Continuation continuation) {
        super(2, continuation);
        this.f = roomDatabase;
        this.g = z;
        this.h = strArr;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        return new fm1(this.f, this.g, this.h, continuation);
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((fm1) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        qt qtVar = qt.COROUTINE_SUSPENDED;
        boolean z = this.e;
        if (!z) {
            d72.y(obj);
            RoomDatabase roomDatabase = this.f;
            r rVar = roomDatabase.f;
            if (rVar == null) {
                im0.v("connectionManager");
                throw null;
            }
            s sVar = new s(roomDatabase, this.g, this.h, null);
            this.e = true;
            if (rVar.f.p(false, sVar, this) == qtVar) {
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
    }
}
