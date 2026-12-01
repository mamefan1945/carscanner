package defpackage;

import androidx.room.InvalidationTracker;
import androidx.room.RoomDatabase;
import androidx.room.Transactor;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class kv extends b02 implements Function2 {
    public Transactor.SQLiteTransactionType e;
    public byte f;
    public /* synthetic */ Object g;
    public final /* synthetic */ boolean h;
    public final /* synthetic */ boolean i;
    public final /* synthetic */ RoomDatabase j;
    public final /* synthetic */ Function1 k;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public kv(RoomDatabase roomDatabase, boolean z, boolean z2, Function1 function1, Continuation continuation) {
        super(2, continuation);
        this.h = z;
        this.i = z2;
        this.j = roomDatabase;
        this.k = function1;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        kv kvVar = new kv(this.j, this.h, this.i, this.k, continuation);
        kvVar.g = obj;
        return kvVar;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((kv) e((Transactor) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    /* JADX WARN: Code duplicated, block: B:36:0x009d A[DONT_INVERT, PHI: r1 r12
  0x009d: PHI (r1v11 androidx.room.Transactor) = (r1v8 androidx.room.Transactor), (r1v15 androidx.room.Transactor) binds: [B:34:0x009a, B:11:0x0026] A[DONT_GENERATE, DONT_INLINE]
  0x009d: PHI (r12v15 java.lang.Object) = (r12v13 java.lang.Object), (r12v0 java.lang.Object) binds: [B:34:0x009a, B:11:0x0026] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:37:0x009f  */
    /* JADX WARN: Code duplicated, block: B:40:0x00aa  */
    /* JADX WARN: Code duplicated, block: B:43:0x00b5  */
    /* JADX WARN: Code duplicated, block: B:45:0x00bd A[RETURN] */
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
        Function1 function1 = this.k;
        RoomDatabase roomDatabase = this.j;
        boolean z = this.i;
        if (b == 0) {
            d72.y(obj);
            Transactor transactor4 = (Transactor) this.g;
            if (!this.h) {
                transactor4.getClass();
                return function1.invoke(((ui1) transactor4).c());
            }
            sQLiteTransactionType = z ? Transactor.SQLiteTransactionType.DEFERRED : Transactor.SQLiteTransactionType.IMMEDIATE;
            if (z) {
                Transactor.SQLiteTransactionType sQLiteTransactionType3 = sQLiteTransactionType;
                transactor = transactor4;
                sQLiteTransactionType2 = sQLiteTransactionType3;
                jv jvVar = new jv(null, function1, (byte) 0);
                this.g = transactor;
                this.e = null;
                this.f = (byte) 3;
                obj = transactor.a(sQLiteTransactionType2, jvVar, this);
                if (obj != qtVar) {
                    if (z) {
                        return obj;
                    }
                    this.g = obj;
                    this.f = (byte) 4;
                    boolB = transactor.b(this);
                    if (boolB != qtVar) {
                        Object obj3 = obj;
                        obj = boolB;
                        obj2 = obj3;
                        if (!((Boolean) obj).booleanValue()) {
                            roomDatabase.getInvalidationTracker().refreshAsync();
                        }
                        return obj2;
                    }
                }
            } else {
                this.g = transactor4;
                this.e = sQLiteTransactionType;
                this.f = (byte) 1;
                Boolean boolB2 = transactor4.b(this);
                if (boolB2 != qtVar) {
                    transactor2 = transactor4;
                    obj = boolB2;
                }
            }
            return qtVar;
        }
        if (b == 1) {
            sQLiteTransactionType = this.e;
            transactor2 = (Transactor) this.g;
            d72.y(obj);
        } else {
            if (b == 2) {
                sQLiteTransactionType = this.e;
                transactor3 = (Transactor) this.g;
                d72.y(obj);
                sQLiteTransactionType2 = sQLiteTransactionType;
                transactor = transactor3;
                jv jvVar2 = new jv(null, function1, (byte) 0);
                this.g = transactor;
                this.e = null;
                this.f = (byte) 3;
                obj = transactor.a(sQLiteTransactionType2, jvVar2, this);
                if (obj != qtVar) {
                    if (z) {
                        return obj;
                    }
                    this.g = obj;
                    this.f = (byte) 4;
                    boolB = transactor.b(this);
                    if (boolB != qtVar) {
                        Object obj4 = obj;
                        obj = boolB;
                        obj2 = obj4;
                    }
                }
                return qtVar;
            }
            if (b == 3) {
                transactor = (Transactor) this.g;
                d72.y(obj);
                if (z) {
                    return obj;
                }
                this.g = obj;
                this.f = (byte) 4;
                boolB = transactor.b(this);
                if (boolB != qtVar) {
                    Object obj5 = obj;
                    obj = boolB;
                    obj2 = obj5;
                }
                return qtVar;
            }
            if (b != 4) {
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
            transactor = transactor2;
            jv jvVar3 = new jv(null, function1, (byte) 0);
            this.g = transactor;
            this.e = null;
            this.f = (byte) 3;
            obj = transactor.a(sQLiteTransactionType2, jvVar3, this);
            if (obj != qtVar) {
                if (z) {
                    return obj;
                }
                this.g = obj;
                this.f = (byte) 4;
                boolB = transactor.b(this);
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
        } else {
            InvalidationTracker invalidationTracker = roomDatabase.getInvalidationTracker();
            this.g = transactor2;
            this.e = sQLiteTransactionType;
            this.f = (byte) 2;
            if (invalidationTracker.c(this) != qtVar) {
                transactor3 = transactor2;
                sQLiteTransactionType2 = sQLiteTransactionType;
                transactor = transactor3;
                jv jvVar4 = new jv(null, function1, (byte) 0);
                this.g = transactor;
                this.e = null;
                this.f = (byte) 3;
                obj = transactor.a(sQLiteTransactionType2, jvVar4, this);
                if (obj != qtVar) {
                    if (z) {
                        return obj;
                    }
                    this.g = obj;
                    this.f = (byte) 4;
                    boolB = transactor.b(this);
                    if (boolB != qtVar) {
                        Object obj7 = obj;
                        obj = boolB;
                        obj2 = obj7;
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
