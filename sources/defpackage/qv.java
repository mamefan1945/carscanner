package defpackage;

import androidx.room.RoomDatabase;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qv extends b02 implements Function1 {
    public final /* synthetic */ byte e;
    public boolean f;
    public final /* synthetic */ RoomDatabase g;
    public final /* synthetic */ Function1 h;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ qv(RoomDatabase roomDatabase, Function1 function1, Continuation continuation, byte b) {
        super(1, continuation);
        this.e = b;
        this.g = roomDatabase;
        this.h = function1;
    }

    @Override // defpackage.je
    public final Continuation i(Continuation continuation) {
        byte b = this.e;
        Function1 function1 = this.h;
        RoomDatabase roomDatabase = this.g;
        switch (b) {
            case 0:
                return new qv(roomDatabase, function1, continuation, (byte) 0);
            default:
                return new qv(roomDatabase, function1, continuation, (byte) 1);
        }
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        Continuation continuation = (Continuation) obj;
        switch (this.e) {
            case 0:
                break;
        }
        return ((qv) i(continuation)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        byte b = this.e;
        Function1 function1 = this.h;
        RoomDatabase roomDatabase = this.g;
        switch (b) {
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
                pv pvVar = new pv(roomDatabase, function1, null);
                this.f = true;
                Object objUseConnection = roomDatabase.useConnection(false, pvVar, this);
                return objUseConnection == qtVar ? qtVar : objUseConnection;
            default:
                qt qtVar2 = qt.COROUTINE_SUSPENDED;
                boolean z2 = this.f;
                try {
                    if (!z2) {
                        d72.y(obj);
                        roomDatabase.beginTransaction();
                        this.f = true;
                        obj = function1.invoke(this);
                        if (obj == qtVar2) {
                            return qtVar2;
                        }
                    } else {
                        if (!z2) {
                            my1.k("call to 'resume' before 'invoke' with coroutine");
                            return null;
                        }
                        d72.y(obj);
                    }
                    roomDatabase.setTransactionSuccessful();
                    roomDatabase.endTransaction();
                    return obj;
                } catch (Throwable th) {
                    roomDatabase.endTransaction();
                    throw th;
                }
        }
    }
}
