package defpackage;

import androidx.sqlite.SQLite;
import androidx.sqlite.SQLiteConnection;
import java.util.concurrent.locks.ReentrantLock;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ub1 {
    public final int a;
    public final Function0 b;
    public final byte c;
    public final ReentrantLock d = new ReentrantLock();
    public int e;
    public boolean f;
    public final er[] g;
    public final ns1 h;
    public final cb i;

    /* JADX WARN: Multi-variable type inference failed */
    public ub1(int i, Function0 function0, int i2) {
        this.a = i;
        this.b = function0;
        this.c = i2;
        this.g = new er[i];
        int i3 = os1.a;
        this.h = new ns1(i);
        this.i = new cb(i);
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0019  */
    public final Object a(ss ssVar) {
        sb1 sb1Var;
        int andDecrement;
        Object objU;
        ns1 ns1Var = this.h;
        int i = ns1Var.a;
        cb cbVar = this.i;
        if (ssVar instanceof sb1) {
            sb1Var = (sb1) ssVar;
            int i2 = sb1Var.f;
            if ((i2 & Integer.MIN_VALUE) != 0) {
                sb1Var.f = i2 - Integer.MIN_VALUE;
            } else {
                sb1Var = new sb1(this, ssVar);
            }
        } else {
            sb1Var = new sb1(this, ssVar);
        }
        Object obj = sb1Var.d;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i3 = sb1Var.f;
        if (i3 == 0) {
            d72.y(obj);
            sb1Var.f = 1;
            do {
                andDecrement = ms1.e.getAndDecrement(ns1Var);
            } while (andDecrement > i);
            if (andDecrement > 0) {
                objU = w82.INSTANCE;
            } else {
                gj gjVarH = aj2.h(pl0.v(sb1Var));
                try {
                    if (!ns1Var.b(gjVarH)) {
                        while (true) {
                            int andDecrement2 = ms1.e.getAndDecrement(ns1Var);
                            if (andDecrement2 <= i) {
                                if (andDecrement2 > 0) {
                                    gjVarH.h(w82.INSTANCE, ns1Var.b);
                                    break;
                                }
                                if (ns1Var.b(gjVarH)) {
                                    break;
                                }
                            }
                        }
                    }
                    objU = gjVarH.u();
                    if (objU != qtVar) {
                        objU = w82.INSTANCE;
                    }
                    if (objU != qtVar) {
                        objU = w82.INSTANCE;
                    }
                } catch (Throwable th) {
                    gjVarH.B();
                    throw th;
                }
            }
            if (objU == qtVar) {
                return qtVar;
            }
        } else {
            if (i3 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            d72.y(obj);
        }
        try {
            ReentrantLock reentrantLock = this.d;
            reentrantLock.lock();
            try {
                if (this.f) {
                    SQLite.throwSQLiteException(21, "Connection pool is closed");
                    throw new tp();
                }
                if (cbVar.isEmpty() && this.e < this.a) {
                    er erVar = new er((SQLiteConnection) this.b.invoke(), this.c);
                    er[] erVarArr = this.g;
                    int i4 = this.e;
                    this.e = i4 + 1;
                    erVarArr[i4] = erVar;
                    cbVar.addLast(erVar);
                }
                er erVar2 = (er) cbVar.removeLast();
                reentrantLock.unlock();
                return erVar2;
            } catch (Throwable th2) {
                reentrantLock.unlock();
                throw th2;
            }
        } catch (Throwable th3) {
            ns1Var.d();
            throw th3;
        }
    }

    /* JADX WARN: Code duplicated, block: B:22:0x0052 A[RETURN] */
    /* JADX WARN: Code duplicated, block: B:23:0x0053  */
    /* JADX WARN: Code duplicated, block: B:30:0x0068 A[Catch: all -> 0x006c, TryCatch #1 {all -> 0x006c, blocks: (B:28:0x0064, B:30:0x0068, B:34:0x0070, B:38:0x0077), top: B:45:0x0064 }] */
    /* JADX WARN: Code duplicated, block: B:33:0x006e  */
    /* JADX WARN: Code duplicated, block: B:34:0x0070 A[Catch: all -> 0x006c, TryCatch #1 {all -> 0x006c, blocks: (B:28:0x0064, B:30:0x0068, B:34:0x0070, B:38:0x0077), top: B:45:0x0064 }] */
    /* JADX WARN: Code duplicated, block: B:36:0x0074 A[RETURN] */
    /* JADX WARN: Code duplicated, block: B:38:0x0077 A[Catch: all -> 0x006c, TRY_LEAVE, TryCatch #1 {all -> 0x006c, blocks: (B:28:0x0064, B:30:0x0068, B:34:0x0070, B:38:0x0077), top: B:45:0x0064 }] */
    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    /* JADX WARN: Unsupported multi-entry loop pattern (BACK_EDGE: B:23:0x0053 -> B:24:0x0055). Please report as a decompilation issue!!! */
    /*  JADX ERROR: JadxOverflowException in pass: RegionMakerVisitor
        jadx.core.utils.exceptions.JadxOverflowException: Regions stack size limit reached
        	at jadx.core.utils.ErrorsCounter.addError(ErrorsCounter.java:59)
        	at jadx.core.utils.ErrorsCounter.error(ErrorsCounter.java:31)
        	at jadx.core.dex.attributes.nodes.NotificationAttrNode.addError(NotificationAttrNode.java:19)
        */
    public final java.lang.Object b(long r8, defpackage.xq r10, defpackage.ss r11) {
        /*
            r7 = this;
            boolean r0 = r11 instanceof defpackage.tb1
            if (r0 == 0) goto L13
            r0 = r11
            tb1 r0 = (defpackage.tb1) r0
            int r1 = r0.i
            r2 = -2147483648(0xffffffff80000000, float:-0.0)
            r3 = r1 & r2
            if (r3 == 0) goto L13
            int r1 = r1 - r2
            r0.i = r1
            goto L18
        L13:
            tb1 r0 = new tb1
            r0.<init>(r7, r11)
        L18:
            java.lang.Object r11 = r0.g
            qt r1 = defpackage.qt.COROUTINE_SUSPENDED
            int r2 = r0.i
            r3 = 1
            r4 = 0
            if (r2 == 0) goto L36
            if (r2 != r3) goto L30
            long r8 = r0.d
            oj1 r10 = r0.f
            kotlin.jvm.functions.Function0 r2 = r0.e
            defpackage.d72.y(r11)     // Catch: java.lang.Throwable -> L2e
            goto L55
        L2e:
            r11 = move-exception
            goto L5f
        L30:
            java.lang.String r7 = "call to 'resume' before 'invoke' with coroutine"
            defpackage.my1.k(r7)
            return r4
        L36:
            defpackage.d72.y(r11)
        L39:
            oj1 r11 = new oj1
            r11.<init>()
            t2 r2 = new t2     // Catch: java.lang.Throwable -> L5a
            r5 = 5
            r2.<init>(r11, r7, r4, r5)     // Catch: java.lang.Throwable -> L5a
            r0.e = r10     // Catch: java.lang.Throwable -> L5a
            r0.f = r11     // Catch: java.lang.Throwable -> L5a
            r0.d = r8     // Catch: java.lang.Throwable -> L5a
            r0.i = r3     // Catch: java.lang.Throwable -> L5a
            java.lang.Object r2 = defpackage.y23.p(r8, r2, r0)     // Catch: java.lang.Throwable -> L5a
            if (r2 != r1) goto L53
            return r1
        L53:
            r2 = r10
            r10 = r11
        L55:
            r11 = r10
            r10 = r2
            r2 = r0
            r0 = r4
            goto L64
        L5a:
            r2 = move-exception
            r6 = r2
            r2 = r10
            r10 = r11
            r11 = r6
        L5f:
            r6 = r11
            r11 = r10
            r10 = r2
            r2 = r0
            r0 = r6
        L64:
            boolean r5 = r0 instanceof defpackage.v22     // Catch: java.lang.Throwable -> L6c
            if (r5 == 0) goto L6e
            r10.invoke()     // Catch: java.lang.Throwable -> L6c
            goto L75
        L6c:
            r8 = move-exception
            goto L78
        L6e:
            if (r0 != 0) goto L77
            java.lang.Object r11 = r11.element     // Catch: java.lang.Throwable -> L6c
            if (r11 == 0) goto L75
            return r11
        L75:
            r0 = r2
            goto L39
        L77:
            throw r0     // Catch: java.lang.Throwable -> L6c
        L78:
            java.lang.Object r9 = r11.element
            er r9 = (defpackage.er) r9
            if (r9 == 0) goto L81
            r7.e(r9)
        L81:
            throw r8
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.ub1.b(long, xq, ss):java.lang.Object");
    }

    public final void c() {
        ReentrantLock reentrantLock = this.d;
        reentrantLock.lock();
        try {
            this.f = true;
            for (er erVar : this.g) {
                if (erVar != null) {
                    erVar.close();
                }
            }
            reentrantLock.unlock();
        } catch (Throwable th) {
            reentrantLock.unlock();
            throw th;
        }
    }

    public final void d(StringBuilder sb) {
        cb cbVar = this.i;
        ReentrantLock reentrantLock = this.d;
        reentrantLock.lock();
        try {
            ps0 ps0VarF = vo.f();
            int i = cbVar.c;
            for (int i2 = 0; i2 < i; i2++) {
                ps0VarF.add(cbVar.get(i2));
            }
            ps0 ps0VarB = vo.b(ps0VarF);
            sb.append('\t' + toString() + " (");
            sb.append("capacity=" + this.a + ", ");
            sb.append("permits=" + Math.max(qb.a.getIntVolatile(this.h, ms1.f), 0) + ", ");
            sb.append("queue=(size=" + ps0VarB.d() + ")[" + uo.L(ps0VarB, null, null, null, null, 63) + ']');
            sb.append(")");
            sb.append('\n');
            er[] erVarArr = this.g;
            int length = erVarArr.length;
            int i3 = 0;
            for (int i4 = 0; i4 < length; i4++) {
                er erVar = erVarArr[i4];
                i3++;
                StringBuilder sb2 = new StringBuilder();
                sb2.append("\t\t[");
                sb2.append(i3);
                sb2.append("] - ");
                sb2.append(erVar != null ? erVar.a.toString() : null);
                sb.append(sb2.toString());
                sb.append('\n');
                if (erVar != null) {
                    erVar.i(sb);
                }
            }
        } finally {
            reentrantLock.unlock();
        }
    }

    public final void e(er erVar) {
        ReentrantLock reentrantLock = this.d;
        reentrantLock.lock();
        try {
            this.i.addLast(erVar);
            reentrantLock.unlock();
            this.h.d();
        } catch (Throwable th) {
            reentrantLock.unlock();
            throw th;
        }
    }
}
