package defpackage;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.FlowCollector;
import kotlinx.coroutines.flow.MutableSharedFlow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class iu1 extends k0 implements MutableSharedFlow, Flow, pf0 {
    public final boolean e;
    public final int f;
    public final ch g;
    public Object[] h;
    public long i;
    public long j;
    public int k;
    public int l;

    /* JADX WARN: Multi-variable type inference failed */
    public iu1(int i, int i2, ch chVar) {
        this.e = i;
        this.f = i2;
        this.g = chVar;
    }

    /* JADX WARN: Code duplicated, block: B:34:0x0081 A[Catch: all -> 0x0038, TryCatch #1 {all -> 0x0038, blocks: (B:15:0x0031, B:32:0x0079, B:34:0x0081, B:38:0x0094, B:41:0x009b, B:42:0x009f, B:43:0x00a0, B:22:0x004a), top: B:52:0x0020 }] */
    /* JADX WARN: Code duplicated, block: B:38:0x0094 A[Catch: all -> 0x0038, TryCatch #1 {all -> 0x0038, blocks: (B:15:0x0031, B:32:0x0079, B:34:0x0081, B:38:0x0094, B:41:0x009b, B:42:0x009f, B:43:0x00a0, B:22:0x004a), top: B:52:0x0020 }] */
    /* JADX WARN: Code duplicated, block: B:56:0x0092 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    /* JADX WARN: Code restructure failed: missing block: B:44:0x00ae, code lost:
    
        if (r10 == r1) goto L45;
     */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r10v10 */
    /* JADX WARN: Type inference failed for: r10v11 */
    /* JADX WARN: Type inference failed for: r10v12 */
    /* JADX WARN: Type inference failed for: r10v13 */
    /* JADX WARN: Type inference failed for: r10v4 */
    /* JADX WARN: Type inference failed for: r10v5 */
    /* JADX WARN: Type inference failed for: r2v12 */
    /* JADX WARN: Type inference failed for: r2v13 */
    /* JADX WARN: Type inference failed for: r2v14 */
    /* JADX WARN: Type inference failed for: r2v4, types: [kotlinx.coroutines.flow.FlowCollector] */
    /* JADX WARN: Type inference failed for: r2v6 */
    /* JADX WARN: Type inference failed for: r2v7 */
    /* JADX WARN: Type inference failed for: r5v1, types: [k0] */
    /* JADX WARN: Type inference failed for: r5v10 */
    /* JADX WARN: Type inference failed for: r5v11 */
    /* JADX WARN: Type inference failed for: r5v12 */
    /* JADX WARN: Type inference failed for: r5v2 */
    /* JADX WARN: Type inference failed for: r5v4, types: [iu1] */
    /* JADX WARN: Type inference failed for: r5v5 */
    /* JADX WARN: Type inference failed for: r5v6 */
    /* JADX WARN: Type inference failed for: r5v7 */
    /* JADX WARN: Type inference failed for: r8v10 */
    /* JADX WARN: Type inference failed for: r8v19 */
    /* JADX WARN: Type inference failed for: r8v7 */
    /* JADX WARN: Type inference failed for: r9v0, types: [kotlinx.coroutines.flow.FlowCollector] */
    /* JADX WARN: Type inference failed for: r9v1 */
    /* JADX WARN: Type inference failed for: r9v11 */
    /* JADX WARN: Type inference failed for: r9v12 */
    /* JADX WARN: Type inference failed for: r9v13 */
    /* JADX WARN: Type inference failed for: r9v14 */
    /* JADX WARN: Type inference failed for: r9v15 */
    /* JADX WARN: Type inference failed for: r9v16 */
    /* JADX WARN: Type inference failed for: r9v17 */
    /* JADX WARN: Type inference failed for: r9v2, types: [m0] */
    /* JADX WARN: Type inference failed for: r9v3 */
    /* JADX WARN: Type inference failed for: r9v4 */
    /* JADX WARN: Type inference failed for: r9v5, types: [ku1] */
    /* JADX WARN: Type inference failed for: r9v6 */
    /* JADX WARN: Type inference failed for: r9v7 */
    /* JADX WARN: Type inference failed for: r9v8, types: [ku1] */
    /* JADX WARN: Unsupported multi-entry loop pattern (BACK_EDGE: B:44:0x00ae -> B:16:0x0034). Please report as a decompilation issue!!! */
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public static defpackage.qt h(defpackage.iu1 r8, kotlinx.coroutines.flow.FlowCollector r9, kotlin.coroutines.Continuation r10) throws java.lang.Throwable {
        /*
            boolean r0 = r10 instanceof defpackage.hu1
            if (r0 == 0) goto L13
            r0 = r10
            hu1 r0 = (defpackage.hu1) r0
            int r1 = r0.j
            r2 = -2147483648(0xffffffff80000000, float:-0.0)
            r3 = r1 & r2
            if (r3 == 0) goto L13
            int r1 = r1 - r2
            r0.j = r1
            goto L18
        L13:
            hu1 r0 = new hu1
            r0.<init>(r8, r10)
        L18:
            java.lang.Object r10 = r0.h
            qt r1 = defpackage.qt.COROUTINE_SUSPENDED
            int r2 = r0.j
            r3 = 3
            r4 = 2
            if (r2 == 0) goto L5d
            r8 = 1
            if (r2 == r8) goto L4e
            if (r2 == r4) goto L42
            if (r2 != r3) goto L3b
            fn0 r8 = r0.g
            ku1 r9 = r0.f
            kotlinx.coroutines.flow.FlowCollector r2 = r0.e
            iu1 r5 = r0.d
            defpackage.d72.y(r10)     // Catch: java.lang.Throwable -> L38
        L34:
            r10 = r2
            r2 = r8
            r8 = r5
            goto L76
        L38:
            r8 = move-exception
            goto Lb4
        L3b:
            java.lang.String r8 = "call to 'resume' before 'invoke' with coroutine"
            defpackage.my1.k(r8)
            r8 = 0
            return r8
        L42:
            fn0 r8 = r0.g
            ku1 r9 = r0.f
            kotlinx.coroutines.flow.FlowCollector r2 = r0.e
            iu1 r5 = r0.d
            defpackage.d72.y(r10)     // Catch: java.lang.Throwable -> L38
            goto L79
        L4e:
            ku1 r9 = r0.f
            kotlinx.coroutines.flow.FlowCollector r8 = r0.e
            iu1 r2 = r0.d
            defpackage.d72.y(r10)     // Catch: java.lang.Throwable -> L5a
            r10 = r8
            r8 = r2
            goto L69
        L5a:
            r8 = move-exception
            r5 = r2
            goto Lb4
        L5d:
            defpackage.d72.y(r10)
            m0 r10 = r8.b()
            ku1 r10 = (defpackage.ku1) r10
            r7 = r10
            r10 = r9
            r9 = r7
        L69:
            kotlin.coroutines.CoroutineContext r2 = r0.b     // Catch: java.lang.Throwable -> Lb1
            r2.getClass()     // Catch: java.lang.Throwable -> Lb1
            en0 r5 = defpackage.fn0.Key     // Catch: java.lang.Throwable -> Lb1
            kotlin.coroutines.g r2 = r2.get(r5)     // Catch: java.lang.Throwable -> Lb1
            fn0 r2 = (defpackage.fn0) r2     // Catch: java.lang.Throwable -> Lb1
        L76:
            r5 = r8
            r8 = r2
            r2 = r10
        L79:
            java.lang.Object r10 = r5.p(r9)     // Catch: java.lang.Throwable -> L38
            i02 r6 = defpackage.ju1.NO_VALUE     // Catch: java.lang.Throwable -> L38
            if (r10 != r6) goto L92
            r0.d = r5     // Catch: java.lang.Throwable -> L38
            r0.e = r2     // Catch: java.lang.Throwable -> L38
            r0.f = r9     // Catch: java.lang.Throwable -> L38
            r0.g = r8     // Catch: java.lang.Throwable -> L38
            r0.j = r4     // Catch: java.lang.Throwable -> L38
            java.lang.Object r10 = r5.f(r9, r0)     // Catch: java.lang.Throwable -> L38
            if (r10 != r1) goto L79
            goto Lb0
        L92:
            if (r8 == 0) goto La0
            boolean r6 = r8.a()     // Catch: java.lang.Throwable -> L38
            if (r6 == 0) goto L9b
            goto La0
        L9b:
            java.util.concurrent.CancellationException r8 = r8.q()     // Catch: java.lang.Throwable -> L38
            throw r8     // Catch: java.lang.Throwable -> L38
        La0:
            r0.d = r5     // Catch: java.lang.Throwable -> L38
            r0.e = r2     // Catch: java.lang.Throwable -> L38
            r0.f = r9     // Catch: java.lang.Throwable -> L38
            r0.g = r8     // Catch: java.lang.Throwable -> L38
            r0.j = r3     // Catch: java.lang.Throwable -> L38
            java.lang.Object r10 = r2.emit(r10, r0)     // Catch: java.lang.Throwable -> L38
            if (r10 != r1) goto L34
        Lb0:
            return r1
        Lb1:
            r10 = move-exception
            r5 = r8
            r8 = r10
        Lb4:
            r5.e(r9)
            throw r8
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.iu1.h(iu1, kotlinx.coroutines.flow.FlowCollector, kotlin.coroutines.Continuation):qt");
    }

    @Override // defpackage.pf0
    public final Flow a(CoroutineContext coroutineContext, int i, ch chVar) {
        return ju1.b(this, coroutineContext, i, chVar);
    }

    @Override // kotlinx.coroutines.flow.SharedFlow, kotlinx.coroutines.flow.Flow
    public final Object collect(FlowCollector flowCollector, Continuation continuation) {
        return h(this, flowCollector, continuation);
    }

    @Override // kotlinx.coroutines.flow.MutableSharedFlow, kotlinx.coroutines.flow.FlowCollector
    public final Object emit(Object obj, Continuation continuation) throws Throwable {
        iu1 iu1Var;
        Throwable th;
        Continuation<w82>[] continuationArrK;
        fu1 fu1Var;
        if (tryEmit(obj)) {
            return w82.INSTANCE;
        }
        gj gjVar = new gj(1, pl0.v(continuation));
        gjVar.v();
        Continuation<w82>[] continuationArrK2 = l0.EMPTY_RESUMES;
        synchronized (this) {
            try {
                if (n(obj)) {
                    try {
                        gjVar.resumeWith(w82.INSTANCE);
                        continuationArrK = k(continuationArrK2);
                        fu1Var = null;
                        iu1Var = this;
                    } catch (Throwable th2) {
                        th = th2;
                        iu1Var = this;
                        throw th;
                    }
                } else {
                    try {
                        iu1Var = this;
                        try {
                            fu1 fu1Var2 = new fu1(iu1Var, l() + ((long) (this.k + this.l)), obj, gjVar);
                            iu1Var.j(fu1Var2);
                            iu1Var.l++;
                            if (iu1Var.f == 0) {
                                continuationArrK2 = iu1Var.k(continuationArrK2);
                            }
                            continuationArrK = continuationArrK2;
                            fu1Var = fu1Var2;
                        } catch (Throwable th3) {
                            th = th3;
                            th = th;
                            throw th;
                        }
                    } catch (Throwable th4) {
                        iu1Var = this;
                        th = th4;
                        throw th;
                    }
                }
                if (fu1Var != null) {
                    gjVar.x(new zi(fu1Var, (byte) 2));
                }
                for (Continuation<w82> continuation2 : continuationArrK) {
                    if (continuation2 != null) {
                        continuation2.resumeWith(w82.INSTANCE);
                    }
                }
                Object objU = gjVar.u();
                qt qtVar = qt.COROUTINE_SUSPENDED;
                if (objU != qtVar) {
                    objU = w82.INSTANCE;
                }
                return objU == qtVar ? objU : w82.INSTANCE;
            } catch (Throwable th5) {
                th = th5;
                iu1Var = this;
            }
        }
    }

    public final Object f(ku1 ku1Var, hu1 hu1Var) {
        gj gjVar = new gj(1, pl0.v(hu1Var));
        gjVar.v();
        synchronized (this) {
            try {
                if (o(ku1Var) < 0) {
                    ku1Var.cont = gjVar;
                } else {
                    gjVar.resumeWith(w82.INSTANCE);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        Object objU = gjVar.u();
        return objU == qt.COROUTINE_SUSPENDED ? objU : w82.INSTANCE;
    }

    public final void g() {
        if (this.f != 0 || this.l > 1) {
            Object[] objArr = this.h;
            objArr.getClass();
            while (this.l > 0) {
                long jL = l();
                int i = this.k;
                int i2 = this.l;
                if (objArr[((int) ((jL + ((long) (i + i2))) - 1)) & (objArr.length - 1)] != ju1.NO_VALUE) {
                    return;
                }
                this.l = i2 - 1;
                ju1.c(objArr, l() + ((long) (this.k + this.l)), null);
            }
        }
    }

    @Override // kotlinx.coroutines.flow.SharedFlow
    public final List getReplayCache() {
        synchronized (this) {
            int iL = (int) ((l() + ((long) this.k)) - this.i);
            if (iL == 0) {
                return y40.INSTANCE;
            }
            ArrayList arrayList = new ArrayList(iL);
            Object[] objArr = this.h;
            objArr.getClass();
            for (int i = 0; i < iL; i++) {
                arrayList.add(objArr[((int) (this.i + ((long) i))) & (objArr.length - 1)]);
            }
            return arrayList;
        }
    }

    public final void i() {
        m0[] m0VarArr;
        Object[] objArr = this.h;
        objArr.getClass();
        ju1.c(objArr, l(), null);
        this.k--;
        long jL = l() + 1;
        if (this.i < jL) {
            this.i = jL;
        }
        if (this.j < jL) {
            if (this.b != 0 && (m0VarArr = this.a) != null) {
                for (m0 m0Var : m0VarArr) {
                    if (m0Var != null) {
                        ku1 ku1Var = (ku1) m0Var;
                        long j = ku1Var.index;
                        if (0 <= j && j < jL) {
                            ku1Var.index = jL;
                        }
                    }
                }
            }
            this.j = jL;
        }
    }

    public final void j(Object obj) {
        int i = this.k + this.l;
        Object[] objArrM = this.h;
        if (objArrM == null) {
            objArrM = m(null, 0, 2);
        } else if (i >= objArrM.length) {
            objArrM = m(objArrM, i, objArrM.length * 2);
        }
        ju1.c(objArrM, l() + ((long) i), obj);
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r11v0, types: [kotlin.coroutines.Continuation[]] */
    /* JADX WARN: Type inference failed for: r11v1 */
    /* JADX WARN: Type inference failed for: r11v10 */
    /* JADX WARN: Type inference failed for: r11v3, types: [java.lang.Object[]] */
    /* JADX WARN: Type inference failed for: r11v4 */
    /* JADX WARN: Type inference failed for: r11v5 */
    /* JADX WARN: Type inference failed for: r11v7 */
    /* JADX WARN: Type inference failed for: r11v8 */
    /* JADX WARN: Type inference failed for: r11v9 */
    /* JADX WARN: Type inference failed for: r6v3 */
    public final Continuation[] k(Continuation[] continuationArr) {
        m0[] m0VarArr;
        ku1 ku1Var;
        Continuation<? super w82> continuation;
        int length = continuationArr.length;
        if (this.b != 0 && (m0VarArr = this.a) != null) {
            int length2 = m0VarArr.length;
            int i = 0;
            continuationArr = continuationArr;
            while (i < length2) {
                m0 m0Var = m0VarArr[i];
                if (m0Var != null && (continuation = (ku1Var = (ku1) m0Var).cont) != null && o(ku1Var) >= 0) {
                    int length3 = continuationArr.length;
                    continuationArr = continuationArr;
                    if (length >= length3) {
                        continuationArr = Arrays.copyOf((Object[]) continuationArr, Math.max(2, continuationArr.length * 2));
                    }
                    ((Continuation[]) continuationArr)[length] = continuation;
                    ku1Var.cont = null;
                    length++;
                }
                i++;
                continuationArr = continuationArr;
            }
        }
        return (Continuation[]) continuationArr;
    }

    public final long l() {
        return Math.min(this.j, this.i);
    }

    public final Object[] m(Object[] objArr, int i, int i2) {
        if (i2 <= 0) {
            my1.k("Buffer size overflow");
            return null;
        }
        Object[] objArr2 = new Object[i2];
        this.h = objArr2;
        if (objArr != null) {
            long jL = l();
            for (int i3 = 0; i3 < i; i3++) {
                long j = ((long) i3) + jL;
                ju1.c(objArr2, j, objArr[((int) j) & (objArr.length - 1)]);
            }
        }
        return objArr2;
    }

    /* JADX WARN: Code duplicated, block: B:28:0x0056  */
    /* JADX WARN: Code duplicated, block: B:31:0x0067  */
    /* JADX WARN: Type inference failed for: r2v0, types: [boolean] */
    public final boolean n(Object obj) {
        int i;
        long jL;
        long j;
        int i2 = this.b;
        ?? r2 = this.e;
        if (i2 != 0) {
            int i3 = this.k;
            int i4 = this.f;
            if (i3 < i4 || this.j > this.i) {
                j(obj);
                i = this.k + 1;
                this.k = i;
                if (i > i4) {
                    i();
                }
                jL = l() + ((long) this.k);
                j = this.i;
                if (((int) (jL - j)) > r2) {
                    q(1 + j, this.j, l() + ((long) this.k), l() + ((long) this.k) + ((long) this.l));
                }
            } else {
                int i5 = gu1.$EnumSwitchMapping$0[this.g.ordinal()];
                if (i5 == 1) {
                    return false;
                }
                if (i5 != 2) {
                    if (i5 != 3) {
                        throw new tp();
                    }
                    j(obj);
                    i = this.k + 1;
                    this.k = i;
                    if (i > i4) {
                        i();
                    }
                    jL = l() + ((long) this.k);
                    j = this.i;
                    if (((int) (jL - j)) > r2) {
                        q(1 + j, this.j, l() + ((long) this.k), l() + ((long) this.k) + ((long) this.l));
                    }
                }
            }
        } else if (r2 != 0) {
            j(obj);
            int i6 = this.k + 1;
            this.k = i6;
            if (i6 > r2) {
                i();
            }
            this.j = l() + ((long) this.k);
            return true;
        }
        return true;
    }

    public final long o(ku1 ku1Var) {
        long j = ku1Var.index;
        if (j >= l() + ((long) this.k) && (this.f > 0 || j > l() || this.l == 0)) {
            return -1L;
        }
        return j;
    }

    public final Object p(ku1 ku1Var) {
        Object obj;
        Continuation<w82>[] continuationArrR = l0.EMPTY_RESUMES;
        synchronized (this) {
            try {
                long jO = o(ku1Var);
                if (jO < 0) {
                    obj = ju1.NO_VALUE;
                } else {
                    long j = ku1Var.index;
                    Object[] objArr = this.h;
                    objArr.getClass();
                    Object obj2 = objArr[((int) jO) & (objArr.length - 1)];
                    if (obj2 instanceof fu1) {
                        obj2 = ((fu1) obj2).value;
                    }
                    ku1Var.index = jO + 1;
                    Object obj3 = obj2;
                    continuationArrR = r(j);
                    obj = obj3;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        for (Continuation<w82> continuation : continuationArrR) {
            if (continuation != null) {
                continuation.resumeWith(w82.INSTANCE);
            }
        }
        return obj;
    }

    public final void q(long j, long j2, long j3, long j4) {
        long jMin = Math.min(j2, j);
        for (long jL = l(); jL < jMin; jL++) {
            Object[] objArr = this.h;
            objArr.getClass();
            ju1.c(objArr, jL, null);
        }
        this.i = j;
        this.j = j2;
        this.k = (int) (j3 - jMin);
        this.l = (int) (j4 - j3);
    }

    public final Continuation[] r(long j) {
        long j2;
        int i;
        long j3;
        Continuation<w82>[] continuationArr;
        Continuation<w82>[] continuationArr2;
        m0[] m0VarArr;
        if (j > this.j) {
            return l0.EMPTY_RESUMES;
        }
        long jL = l();
        long j4 = ((long) this.k) + jL;
        int i2 = this.f;
        if (i2 == 0 && this.l > 0) {
            j4++;
        }
        int i3 = 0;
        if (this.b != 0 && (m0VarArr = this.a) != null) {
            for (m0 m0Var : m0VarArr) {
                if (m0Var != null) {
                    long j5 = ((ku1) m0Var).index;
                    if (0 <= j5 && j5 < j4) {
                        j4 = j5;
                    }
                }
            }
        }
        if (j4 <= this.j) {
            return l0.EMPTY_RESUMES;
        }
        long jL2 = l() + ((long) this.k);
        int i4 = this.b;
        int iMin = this.l;
        if (i4 > 0) {
            iMin = Math.min(iMin, i2 - ((int) (jL2 - j4)));
        }
        Continuation<w82>[] continuationArr3 = l0.EMPTY_RESUMES;
        long j6 = ((long) this.l) + jL2;
        if (iMin > 0) {
            Continuation<w82>[] continuationArr4 = new Continuation[iMin];
            Object[] objArr = this.h;
            objArr.getClass();
            j3 = 1;
            long j7 = jL2;
            while (true) {
                if (jL2 >= j6) {
                    j2 = j4;
                    i = i2;
                    continuationArr2 = continuationArr4;
                    jL2 = j7;
                    break;
                }
                j2 = j4;
                Object obj = objArr[((int) jL2) & (objArr.length - 1)];
                i02 i02Var = ju1.NO_VALUE;
                if (obj != i02Var) {
                    obj.getClass();
                    fu1 fu1Var = (fu1) obj;
                    i = i2;
                    int i5 = i3 + 1;
                    continuationArr2 = continuationArr4;
                    continuationArr2[i3] = fu1Var.cont;
                    ju1.c(objArr, jL2, i02Var);
                    ju1.c(objArr, j7, fu1Var.value);
                    long j8 = j7 + 1;
                    if (i5 >= iMin) {
                        jL2 = j8;
                        break;
                    }
                    j7 = j8;
                    i3 = i5;
                } else {
                    i = i2;
                    continuationArr2 = continuationArr4;
                }
                jL2++;
                j4 = j2;
                i2 = i;
                continuationArr4 = continuationArr2;
            }
            continuationArr = continuationArr2;
        } else {
            j2 = j4;
            i = i2;
            j3 = 1;
            continuationArr = continuationArr3;
        }
        long jMax = Math.max(this.i, Math.max(jL, jL2 - (this.e ? 1L : 0L)));
        if (i == 0 && jMax < j6) {
            Object[] objArr2 = this.h;
            objArr2.getClass();
            if (im0.c(objArr2[((int) jMax) & (objArr2.length - 1)], ju1.NO_VALUE)) {
                jL2 += j3;
                jMax += j3;
            }
        }
        long j9 = jL2;
        q(jMax, this.b == 0 ? j9 : j2, j9, j6);
        g();
        return continuationArr.length == 0 ? continuationArr : k(continuationArr);
    }

    @Override // kotlinx.coroutines.flow.MutableSharedFlow
    public final void resetReplayCache() throws Throwable {
        iu1 iu1Var;
        synchronized (this) {
            try {
                iu1Var = this;
                try {
                    iu1Var.q(l() + ((long) this.k), this.j, l() + ((long) this.k), l() + ((long) this.k) + ((long) this.l));
                } catch (Throwable th) {
                    th = th;
                    Throwable th2 = th;
                    throw th2;
                }
            } catch (Throwable th3) {
                th = th3;
                iu1Var = this;
            }
        }
    }

    @Override // kotlinx.coroutines.flow.MutableSharedFlow
    public final boolean tryEmit(Object obj) {
        int i;
        boolean z;
        Continuation<w82>[] continuationArrK = l0.EMPTY_RESUMES;
        synchronized (this) {
            if (n(obj)) {
                continuationArrK = k(continuationArrK);
                z = true;
            } else {
                z = false;
            }
        }
        for (Continuation<w82> continuation : continuationArrK) {
            if (continuation != null) {
                continuation.resumeWith(w82.INSTANCE);
            }
        }
        return z;
    }
}
