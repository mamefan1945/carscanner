package defpackage;

import androidx.room.PooledConnection;
import androidx.room.RoomDatabase;
import androidx.room.TransactorKt;
import androidx.room.w;
import androidx.room.x;
import java.lang.reflect.InvocationTargetException;
import java.util.LinkedHashMap;
import java.util.Locale;
import java.util.Map;
import java.util.Set;
import java.util.concurrent.atomic.AtomicBoolean;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s52 {
    public static final g52 Companion = new g52();
    public static final String[] l = {"INSERT", "UPDATE", "DELETE"};
    public final RoomDatabase a;
    public final Map b;
    public final Map c;
    public final boolean d;
    public final qm0 e;
    public final String[] g;
    public final o81 h;
    public final k11 i;
    public final AtomicBoolean j = new AtomicBoolean(false);
    public Function0 k = new m3(6);
    public final LinkedHashMap f = new LinkedHashMap();

    public s52(RoomDatabase roomDatabase, Map map, Map map2, String[] strArr, boolean z, qm0 qm0Var) {
        String lowerCase;
        this.a = roomDatabase;
        this.b = map;
        this.c = map2;
        this.d = z;
        this.e = qm0Var;
        int length = strArr.length;
        String[] strArr2 = new String[length];
        for (int i = 0; i < length; i++) {
            String str = strArr[i];
            Locale locale = Locale.ROOT;
            String lowerCase2 = str.toLowerCase(locale);
            lowerCase2.getClass();
            this.f.put(lowerCase2, Integer.valueOf(i));
            String str2 = (String) this.b.get(strArr[i]);
            if (str2 != null) {
                lowerCase = str2.toLowerCase(locale);
                lowerCase.getClass();
            } else {
                lowerCase = null;
            }
            if (lowerCase != null) {
                lowerCase2 = lowerCase;
            }
            strArr2[i] = lowerCase2;
        }
        this.g = strArr2;
        for (Map.Entry entry : this.b.entrySet()) {
            String str3 = (String) entry.getValue();
            Locale locale2 = Locale.ROOT;
            String lowerCase3 = str3.toLowerCase(locale2);
            lowerCase3.getClass();
            if (this.f.containsKey(lowerCase3)) {
                String lowerCase4 = ((String) entry.getKey()).toLowerCase(locale2);
                lowerCase4.getClass();
                LinkedHashMap linkedHashMap = this.f;
                linkedHashMap.put(lowerCase4, wv0.A(linkedHashMap, lowerCase3));
            }
        }
        this.h = new o81(this.g.length);
        this.i = new k11(this.g.length);
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public final Object a(PooledConnection pooledConnection, ss ssVar) {
        h52 h52Var;
        if (ssVar instanceof h52) {
            h52Var = (h52) ssVar;
            int i = h52Var.g;
            if ((i & Integer.MIN_VALUE) != 0) {
                h52Var.g = i - Integer.MIN_VALUE;
            } else {
                h52Var = new h52(this, ssVar);
            }
        } else {
            h52Var = new h52(this, ssVar);
        }
        Object objD = h52Var.e;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = h52Var.g;
        if (i2 == 0) {
            d72.y(objD);
            vs1 vs1Var = new vs1((byte) 3);
            h52Var.d = pooledConnection;
            h52Var.g = 1;
            objD = pooledConnection.d("SELECT * FROM room_table_modification_log WHERE invalidated = 1", vs1Var, h52Var);
            if (objD != qtVar) {
            }
            return qtVar;
        }
        if (i2 != 1) {
            if (i2 != 2) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            Set set = (Set) h52Var.d;
            d72.y(objD);
            return set;
        }
        pooledConnection = (PooledConnection) h52Var.d;
        d72.y(objD);
        Set set2 = (Set) objD;
        if (!set2.isEmpty()) {
            h52Var.d = set2;
            h52Var.g = 2;
            if (TransactorKt.execSQL(pooledConnection, "UPDATE room_table_modification_log SET invalidated = 0 WHERE invalidated = 1", h52Var) == qtVar) {
                return qtVar;
            }
        }
        return set2;
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public final Object b(ss ssVar) throws Throwable {
        l52 l52Var;
        ao aoVar;
        Object value;
        int[] iArr;
        if (ssVar instanceof l52) {
            l52Var = (l52) ssVar;
            int i = l52Var.g;
            if ((i & Integer.MIN_VALUE) != 0) {
                l52Var.g = i - Integer.MIN_VALUE;
            } else {
                l52Var = new l52(this, ssVar);
            }
        } else {
            l52Var = new l52(this, ssVar);
        }
        Object objUseConnection = l52Var.e;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = l52Var.g;
        if (i2 == 0) {
            d72.y(objUseConnection);
            RoomDatabase roomDatabase = this.a;
            ao aoVar2 = roomDatabase.h;
            if (!aoVar2.k()) {
                return b50.INSTANCE;
            }
            try {
                if (!this.j.compareAndSet(true, false)) {
                    b50 b50Var = b50.INSTANCE;
                    aoVar2.u();
                    return b50Var;
                }
                if (!((Boolean) this.k.invoke()).booleanValue()) {
                    b50 b50Var2 = b50.INSTANCE;
                    aoVar2.u();
                    return b50Var2;
                }
                w wVar = new w(this, null);
                l52Var.d = aoVar2;
                l52Var.g = 1;
                objUseConnection = roomDatabase.useConnection(false, wVar, l52Var);
                if (objUseConnection == qtVar) {
                    return qtVar;
                }
                aoVar = aoVar2;
            } catch (Throwable th) {
                th = th;
                aoVar = aoVar2;
                aoVar.u();
                throw th;
            }
        } else {
            if (i2 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            aoVar = l52Var.d;
            try {
                d72.y(objUseConnection);
            } catch (Throwable th2) {
                th = th2;
                aoVar.u();
                throw th;
            }
        }
        Set set = (Set) objUseConnection;
        if (!set.isEmpty()) {
            k11 k11Var = this.i;
            if (!set.isEmpty()) {
                xx1 xx1Var = (xx1) k11Var.b;
                do {
                    value = xx1Var.getValue();
                    int[] iArr2 = (int[]) value;
                    int length = iArr2.length;
                    iArr = new int[length];
                    for (int i3 = 0; i3 < length; i3++) {
                        iArr[i3] = set.contains(Integer.valueOf(i3)) ? iArr2[i3] + 1 : iArr2[i3];
                    }
                } while (!xx1Var.compareAndSet(value, iArr));
            }
            this.e.invoke(set);
        }
        aoVar.u();
        return set;
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public final Object c(String[] strArr, pm0 pm0Var, pm0 pm0Var2, Continuation continuation) throws IllegalAccessException, InvocationTargetException {
        m52 m52Var;
        int[] iArr;
        if (continuation instanceof m52) {
            m52Var = (m52) continuation;
            int i = m52Var.h;
            if ((i & Integer.MIN_VALUE) != 0) {
                m52Var.h = i - Integer.MIN_VALUE;
            } else {
                m52Var = new m52(this, continuation);
            }
        } else {
            m52Var = new m52(this, continuation);
        }
        Object objB = m52Var.f;
        Object obj = qt.COROUTINE_SUSPENDED;
        int i2 = m52Var.h;
        boolean z = true;
        try {
            if (i2 == 0) {
                d72.y(objB);
                int[] iArr2 = (int[]) h(strArr).b;
                pm0Var.invoke();
                m52Var.d = pm0Var2;
                m52Var.e = iArr2;
                m52Var.h = 1;
                objB = b(m52Var);
                if (objB == obj) {
                    return obj;
                }
                iArr = iArr2;
            } else {
                if (i2 != 1) {
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                iArr = m52Var.e;
                pm0Var2 = m52Var.d;
                d72.y(objB);
            }
            Set set = (Set) objB;
            if (iArr.length != 0) {
                int length = iArr.length;
                int i3 = 0;
                while (true) {
                    if (i3 >= length) {
                        z = false;
                        break;
                    }
                    if (set.contains(new Integer(iArr[i3]))) {
                        break;
                    }
                    i3++;
                }
            } else if (set.isEmpty()) {
                z = false;
                break;
            }
            Boolean boolValueOf = Boolean.valueOf(z);
            pm0Var2.invoke();
            return boolValueOf;
        } catch (Throwable th) {
            pm0Var2.invoke();
            throw th;
        }
    }

    public final void d(pm0 pm0Var, pm0 pm0Var2) {
        pm0Var.getClass();
        pm0Var2.getClass();
        if (this.j.compareAndSet(false, true)) {
            pm0Var.invoke();
            oh.a(this.a.getCoroutineScope(), new jt(jt.Key), null, new hl(this, pm0Var2, null, (byte) 14), 2);
        }
    }

    /* JADX WARN: Code duplicated, block: B:21:0x007b  */
    /* JADX WARN: Code duplicated, block: B:23:0x0081  */
    /* JADX WARN: Code duplicated, block: B:24:0x0084  */
    /* JADX WARN: Code duplicated, block: B:29:0x00e5  */
    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    /* JADX WARN: Code restructure failed: missing block: B:17:0x0066, code lost:
    
        if (r15 == r1) goto L27;
     */
    /* JADX WARN: Code restructure failed: missing block: B:26:0x00e0, code lost:
    
        if (r15 == r1) goto L27;
     */
    /* JADX WARN: Code restructure failed: missing block: B:27:0x00e2, code lost:
    
        return r1;
     */
    /* JADX WARN: Unsupported multi-entry loop pattern (BACK_EDGE: B:26:0x00e0 -> B:28:0x00e3). Please report as a decompilation issue!!! */
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public final java.lang.Object e(androidx.room.Transactor r13, int r14, defpackage.ss r15) {
        /*
            Method dump skipped, instruction units count: 232
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.s52.e(androidx.room.Transactor, int, ss):java.lang.Object");
    }

    /* JADX WARN: Code duplicated, block: B:16:0x004e  */
    /* JADX WARN: Code duplicated, block: B:18:0x0090 A[RETURN] */
    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    /* JADX WARN: Unsupported multi-entry loop pattern (BACK_EDGE: B:17:0x008e -> B:19:0x0091). Please report as a decompilation issue!!! */
    /*  JADX ERROR: JadxOverflowException in pass: RegionMakerVisitor
        jadx.core.utils.exceptions.JadxOverflowException: Regions stack size limit reached
        	at jadx.core.utils.ErrorsCounter.addError(ErrorsCounter.java:59)
        	at jadx.core.utils.ErrorsCounter.error(ErrorsCounter.java:31)
        	at jadx.core.dex.attributes.nodes.NotificationAttrNode.addError(NotificationAttrNode.java:19)
        */
    public final java.lang.Object f(androidx.room.Transactor r9, int r10, defpackage.ss r11) {
        /*
            r8 = this;
            boolean r0 = r11 instanceof defpackage.o52
            if (r0 == 0) goto L13
            r0 = r11
            o52 r0 = (defpackage.o52) r0
            int r1 = r0.k
            r2 = -2147483648(0xffffffff80000000, float:-0.0)
            r3 = r1 & r2
            if (r3 == 0) goto L13
            int r1 = r1 - r2
            r0.k = r1
            goto L18
        L13:
            o52 r0 = new o52
            r0.<init>(r8, r11)
        L18:
            java.lang.Object r11 = r0.i
            qt r1 = defpackage.qt.COROUTINE_SUSPENDED
            int r2 = r0.k
            r3 = 1
            if (r2 == 0) goto L3a
            if (r2 != r3) goto L33
            int r8 = r0.h
            int r9 = r0.g
            java.lang.String[] r10 = r0.f
            java.lang.String r2 = r0.e
            androidx.room.PooledConnection r4 = r0.d
            defpackage.d72.y(r11)
            r11 = r10
            r10 = r4
            goto L91
        L33:
            java.lang.String r8 = "call to 'resume' before 'invoke' with coroutine"
            defpackage.my1.k(r8)
            r8 = 0
            return r8
        L3a:
            defpackage.d72.y(r11)
            java.lang.String[] r8 = r8.g
            r8 = r8[r10]
            java.lang.String[] r10 = defpackage.s52.l
            r11 = 0
            r2 = 3
            r7 = r2
            r2 = r8
            r8 = r7
            r7 = r10
            r10 = r9
            r9 = r11
            r11 = r7
        L4c:
            if (r9 >= r8) goto L93
            r4 = r11[r9]
            g52 r5 = defpackage.s52.Companion
            r5.getClass()
            java.lang.StringBuilder r5 = new java.lang.StringBuilder
            java.lang.String r6 = "room_table_modification_trigger_"
            r5.<init>(r6)
            r5.append(r2)
            r6 = 95
            r5.append(r6)
            r5.append(r4)
            java.lang.String r4 = r5.toString()
            java.lang.StringBuilder r5 = new java.lang.StringBuilder
            java.lang.String r6 = "DROP TRIGGER IF EXISTS `"
            r5.<init>(r6)
            r5.append(r4)
            r4 = 96
            r5.append(r4)
            java.lang.String r4 = r5.toString()
            r0.d = r10
            r0.e = r2
            r0.f = r11
            r0.g = r9
            r0.h = r8
            r0.k = r3
            java.lang.Object r4 = androidx.room.TransactorKt.execSQL(r10, r4, r0)
            if (r4 != r1) goto L91
            return r1
        L91:
            int r9 = r9 + r3
            goto L4c
        L93:
            w82 r8 = defpackage.w82.INSTANCE
            return r8
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.s52.f(androidx.room.Transactor, int, ss):java.lang.Object");
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public final Object g(ss ssVar) {
        p52 p52Var;
        ao aoVar;
        if (ssVar instanceof p52) {
            p52Var = (p52) ssVar;
            int i = p52Var.g;
            if ((i & Integer.MIN_VALUE) != 0) {
                p52Var.g = i - Integer.MIN_VALUE;
            } else {
                p52Var = new p52(this, ssVar);
            }
        } else {
            p52Var = new p52(this, ssVar);
        }
        Object obj = p52Var.e;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = p52Var.g;
        if (i2 == 0) {
            d72.y(obj);
            RoomDatabase roomDatabase = this.a;
            ao aoVar2 = roomDatabase.h;
            if (aoVar2.k()) {
                try {
                    x xVar = new x(this, null);
                    p52Var.d = aoVar2;
                    p52Var.g = 1;
                    if (roomDatabase.useConnection(false, xVar, p52Var) == qtVar) {
                        return qtVar;
                    }
                    aoVar = aoVar2;
                    aoVar.u();
                } catch (Throwable th) {
                    th = th;
                    aoVar = aoVar2;
                    aoVar.u();
                    throw th;
                }
            }
        } else {
            if (i2 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            aoVar = p52Var.d;
            try {
                d72.y(obj);
                aoVar.u();
            } catch (Throwable th2) {
                th = th2;
                aoVar.u();
                throw th;
            }
        }
        return w82.INSTANCE;
    }

    public final z91 h(String[] strArr) {
        strArr.getClass();
        gt1 gt1Var = new gt1();
        for (String str : strArr) {
            String lowerCase = str.toLowerCase(Locale.ROOT);
            lowerCase.getClass();
            Set set = (Set) this.c.get(lowerCase);
            if (set != null) {
                gt1Var.addAll(set);
            } else {
                gt1Var.add(str);
            }
        }
        String[] strArr2 = (String[]) gw.a(gt1Var).toArray(new String[0]);
        int length = strArr2.length;
        int[] iArr = new int[length];
        for (int i = 0; i < length; i++) {
            String str2 = strArr2[i];
            String lowerCase2 = str2.toLowerCase(Locale.ROOT);
            lowerCase2.getClass();
            Integer num = (Integer) this.f.get(lowerCase2);
            if (num == null) {
                jj1.h("There is no table with name ".concat(str2));
                return null;
            }
            iArr[i] = num.intValue();
        }
        return new z91(strArr2, iArr);
    }
}
