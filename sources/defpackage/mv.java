package defpackage;

import androidx.room.RoomDatabase;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mv extends b02 implements Function2 {
    public boolean e;
    public final /* synthetic */ CoroutineContext f;
    public final /* synthetic */ RoomDatabase g;
    public final /* synthetic */ boolean h;
    public final /* synthetic */ boolean i;
    public final /* synthetic */ Function1 j;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public mv(CoroutineContext coroutineContext, RoomDatabase roomDatabase, boolean z, boolean z2, Function1 function1, Continuation continuation) {
        super(2, continuation);
        this.f = coroutineContext;
        this.g = roomDatabase;
        this.h = z;
        this.i = z2;
        this.j = function1;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        return new mv(this.f, this.g, this.h, this.i, this.j, continuation);
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((mv) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) throws Throwable {
        qt qtVar = qt.COROUTINE_SUSPENDED;
        boolean z = this.e;
        if (z) {
            if (z) {
                d72.y(obj);
                return obj;
            }
            my1.k("call to 'resume' before 'invoke' with coroutine");
            return null;
        }
        d72.y(obj);
        lv lvVar = new lv(this.g, this.h, this.i, this.j, (Continuation) null);
        this.e = true;
        Object objB = oh.b(this.f, lvVar, this);
        return objB == qtVar ? qtVar : objB;
    }
}
