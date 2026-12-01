package defpackage;

import androidx.room.InvalidationTracker;
import androidx.room.RoomDatabase;
import androidx.room.Transactor;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pv extends b02 implements Function2 {
    public Transactor.SQLiteTransactionType e;
    public byte f;
    public /* synthetic */ Object g;
    public final /* synthetic */ RoomDatabase h;
    public final /* synthetic */ Function1 i;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public pv(RoomDatabase roomDatabase, Function1 function1, Continuation continuation) {
        super(2, continuation);
        this.h = roomDatabase;
        this.i = function1;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        pv pvVar = new pv(this.h, this.i, continuation);
        pvVar.g = obj;
        return pvVar;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((pv) e((Transactor) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    /* JADX WARN: Code duplicated, block: B:33:0x0093 A[PHI: r1 r11
  0x0093: PHI (r1v7 androidx.room.Transactor) = (r1v4 androidx.room.Transactor), (r1v11 androidx.room.Transactor) binds: [B:31:0x0090, B:15:0x0029] A[DONT_GENERATE, DONT_INLINE]
  0x0093: PHI (r11v13 java.lang.Object) = (r11v11 java.lang.Object), (r11v0 java.lang.Object) binds: [B:31:0x0090, B:15:0x0029] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:36:0x009e  */
    /* JADX WARN: Code duplicated, block: B:39:0x00a9  */
    @Override // defpackage.je
    public final Object k(Object obj) {
        Transactor.SQLiteTransactionType sQLiteTransactionType;
        Transactor transactor;
        Transactor.SQLiteTransactionType sQLiteTransactionType2;
        Transactor transactor2;
        Transactor transactor3;
        Boolean boolB;
        Object obj2;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        byte b = this.f;
        RoomDatabase roomDatabase = this.h;
        if (b == 0) {
            d72.y(obj);
            Transactor transactor4 = (Transactor) this.g;
            sQLiteTransactionType = Transactor.SQLiteTransactionType.IMMEDIATE;
            this.g = transactor4;
            this.e = sQLiteTransactionType;
            this.f = (byte) 1;
            Boolean boolB2 = transactor4.b(this);
            if (boolB2 != qtVar) {
                transactor = transactor4;
                obj = boolB2;
            }
            return qtVar;
        }
        if (b == 1) {
            sQLiteTransactionType = this.e;
            transactor = (Transactor) this.g;
            d72.y(obj);
        } else {
            if (b == 2) {
                sQLiteTransactionType = this.e;
                transactor3 = (Transactor) this.g;
                d72.y(obj);
                sQLiteTransactionType2 = sQLiteTransactionType;
                transactor2 = transactor3;
                ov ovVar = new ov(null, this.i, (byte) 0);
                this.g = transactor2;
                this.e = null;
                this.f = (byte) 3;
                obj = transactor2.a(sQLiteTransactionType2, ovVar, this);
                if (obj != qtVar) {
                    this.g = obj;
                    this.f = (byte) 4;
                    boolB = transactor2.b(this);
                    if (boolB != qtVar) {
                        Object obj3 = obj;
                        obj = boolB;
                        obj2 = obj3;
                    }
                }
                return qtVar;
            }
            if (b == 3) {
                transactor2 = (Transactor) this.g;
                d72.y(obj);
                this.g = obj;
                this.f = (byte) 4;
                boolB = transactor2.b(this);
                if (boolB != qtVar) {
                    Object obj4 = obj;
                    obj = boolB;
                    obj2 = obj4;
                }
                return qtVar;
            }
            if (b != 4) {
                if (b == 5) {
                    d72.y(obj);
                    return obj;
                }
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            obj2 = this.g;
            d72.y(obj);
        }
        if (!((Boolean) obj).booleanValue()) {
            roomDatabase.getInvalidationTracker().refreshAsync();
        }
        return obj2;
        if (((Boolean) obj).booleanValue()) {
            sQLiteTransactionType2 = sQLiteTransactionType;
            transactor2 = transactor;
            ov ovVar2 = new ov(null, this.i, (byte) 0);
            this.g = transactor2;
            this.e = null;
            this.f = (byte) 3;
            obj = transactor2.a(sQLiteTransactionType2, ovVar2, this);
            if (obj != qtVar) {
                this.g = obj;
                this.f = (byte) 4;
                boolB = transactor2.b(this);
                if (boolB != qtVar) {
                    Object obj5 = obj;
                    obj = boolB;
                    obj2 = obj5;
                    if (!((Boolean) obj).booleanValue()) {
                        roomDatabase.getInvalidationTracker().refreshAsync();
                    }
                    return obj2;
                }
            }
        } else {
            InvalidationTracker invalidationTracker = roomDatabase.getInvalidationTracker();
            this.g = transactor;
            this.e = sQLiteTransactionType;
            this.f = (byte) 2;
            if (invalidationTracker.c(this) != qtVar) {
                transactor3 = transactor;
                sQLiteTransactionType2 = sQLiteTransactionType;
                transactor2 = transactor3;
                ov ovVar3 = new ov(null, this.i, (byte) 0);
                this.g = transactor2;
                this.e = null;
                this.f = (byte) 3;
                obj = transactor2.a(sQLiteTransactionType2, ovVar3, this);
                if (obj != qtVar) {
                    this.g = obj;
                    this.f = (byte) 4;
                    boolB = transactor2.b(this);
                    if (boolB != qtVar) {
                        Object obj6 = obj;
                        obj = boolB;
                        obj2 = obj6;
                        if (!((Boolean) obj).booleanValue()) {
                            roomDatabase.getInvalidationTracker().refreshAsync();
                        }
                        return obj2;
                    }
                }
            }
        }
        return qtVar;
    }
}
