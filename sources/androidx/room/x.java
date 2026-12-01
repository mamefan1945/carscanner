package androidx.room;

import defpackage.b02;
import defpackage.d72;
import defpackage.my1;
import defpackage.n81;
import defpackage.o81;
import defpackage.qt;
import defpackage.r52;
import defpackage.s52;
import defpackage.w82;
import java.util.concurrent.locks.ReentrantLock;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class x extends b02 implements Function2 {
    public ReentrantLock e;
    public byte f;
    public /* synthetic */ Object g;
    public final /* synthetic */ s52 h;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public x(s52 s52Var, Continuation continuation) {
        super(2, continuation);
        this.h = s52Var;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        x xVar = new x(this.h, continuation);
        xVar.g = obj;
        return xVar;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((x) e((Transactor) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    /* JADX WARN: Code duplicated, block: B:25:0x0062  */
    @Override // defpackage.je
    public final Object k(Object obj) throws Throwable {
        Transactor transactor;
        Object objB;
        o81 o81Var;
        ReentrantLock reentrantLock;
        n81[] n81VarArr;
        n81 n81Var;
        o81 o81Var2;
        ReentrantLock reentrantLock2;
        boolean z;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        byte b = this.f;
        boolean z2 = false;
        boolean z3 = true;
        if (b == 0) {
            d72.y(obj);
            transactor = (Transactor) this.g;
            this.g = transactor;
            this.f = (byte) 1;
            objB = transactor.b(this);
            if (objB != qtVar) {
            }
            return qtVar;
        }
        if (b != 1) {
            if (b != 2) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            reentrantLock2 = this.e;
            o81Var2 = (o81) this.g;
            try {
                d72.y(obj);
                reentrantLock = reentrantLock2;
                o81Var = o81Var2;
                o81Var.f = false;
                reentrantLock.unlock();
                return w82.INSTANCE;
            } catch (Throwable th) {
                th = th;
                z = false;
                try {
                    o81Var2.f = z;
                    throw th;
                } catch (Throwable th2) {
                    th = th2;
                    reentrantLock = reentrantLock2;
                    reentrantLock.unlock();
                    throw th;
                }
            }
        }
        transactor = (Transactor) this.g;
        d72.y(obj);
        objB = obj;
        if (((Boolean) objB).booleanValue()) {
            return w82.INSTANCE;
        }
        s52 s52Var = this.h;
        o81Var = s52Var.h;
        reentrantLock = o81Var.e;
        reentrantLock.lock();
        try {
            o81Var.f = true;
            ReentrantLock reentrantLock3 = o81Var.a;
            reentrantLock3.lock();
            try {
                if (o81Var.d) {
                    o81Var.d = false;
                    int length = o81Var.b.length;
                    n81VarArr = new n81[length];
                    int i = 0;
                    boolean z4 = false;
                    while (i < length) {
                        boolean z5 = o81Var.b[i] > 0 ? z3 : z2;
                        boolean[] zArr = o81Var.c;
                        if (z5 != zArr[i]) {
                            zArr[i] = z5;
                            n81Var = z5 ? n81.ADD : n81.REMOVE;
                            z4 = true;
                        } else {
                            n81Var = n81.NO_OP;
                        }
                        n81VarArr[i] = n81Var;
                        i++;
                        z2 = false;
                        z3 = true;
                    }
                    if (!z4) {
                        n81VarArr = null;
                    }
                } else {
                    n81VarArr = null;
                }
                reentrantLock3.unlock();
                if (n81VarArr != null) {
                    try {
                        if (n81VarArr.length != 0) {
                            Transactor.SQLiteTransactionType sQLiteTransactionType = Transactor.SQLiteTransactionType.IMMEDIATE;
                            r52 r52Var = new r52(n81VarArr, s52Var, transactor, null);
                            this.g = o81Var;
                            this.e = reentrantLock;
                            this.f = (byte) 2;
                            if (transactor.a(sQLiteTransactionType, r52Var, this) != qtVar) {
                                o81Var2 = o81Var;
                                reentrantLock2 = reentrantLock;
                                reentrantLock = reentrantLock2;
                                o81Var = o81Var2;
                            }
                            return qtVar;
                        }
                    } catch (Throwable th3) {
                        th = th3;
                        o81Var2 = o81Var;
                        reentrantLock2 = reentrantLock;
                        z = false;
                        o81Var2.f = z;
                        throw th;
                    }
                }
                o81Var.f = false;
                reentrantLock.unlock();
                return w82.INSTANCE;
            } catch (Throwable th4) {
                reentrantLock3.unlock();
                throw th4;
            }
        } catch (Throwable th5) {
            th = th5;
            reentrantLock.unlock();
            throw th;
        }
    }
}
