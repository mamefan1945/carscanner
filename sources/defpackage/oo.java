package defpackage;

import com.google.common.collect.ImmutableList;
import com.google.common.collect.ImmutableMap;
import com.google.common.collect.ImmutableSet;
import com.google.common.collect.d;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Iterator;
import java.util.Map;
import java.util.function.Function;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class oo implements Function {
    public final /* synthetic */ byte a;

    public /* synthetic */ oo(byte b) {
        this.a = b;
    }

    @Override // java.util.function.Function
    public final Object apply(Object obj) {
        ri1 ri1Var;
        switch (this.a) {
            case 0:
                ArrayList arrayList = ((d) obj).a;
                ImmutableList.Builder builder = new ImmutableList.Builder(arrayList.size());
                ri1 ri1Var2 = ri1.c;
                Collections.sort(arrayList, s21.c);
                Iterator it = arrayList.iterator();
                xm0 xm0Var = it instanceof xm0 ? (xm0) it : new xm0(it);
                while (true) {
                    if (!xm0Var.hasNext()) {
                        ImmutableList immutableListBuild = builder.build();
                        if (immutableListBuild.isEmpty()) {
                            return ok0.b;
                        }
                        if (immutableListBuild.size() == 1) {
                            Iterator<E> it2 = immutableListBuild.iterator();
                            Object next = it2.next();
                            if (it2.hasNext()) {
                                StringBuilder sb = new StringBuilder("expected one element but was: <");
                                sb.append(next);
                                for (int i = 0; i < 4 && it2.hasNext(); i++) {
                                    sb.append(", ");
                                    sb.append(it2.next());
                                }
                                if (it2.hasNext()) {
                                    sb.append(", ...");
                                }
                                sb.append('>');
                                throw new IllegalArgumentException(sb.toString());
                            }
                            if (((ri1) next).equals(ri1.c)) {
                                return ok0.c;
                            }
                        }
                        return new ok0(immutableListBuild);
                    }
                    ri1 ri1Var3 = (ri1) xm0Var.next();
                    while (xm0Var.hasNext()) {
                        if (!xm0Var.b) {
                            xm0Var.c = xm0Var.a.next();
                            xm0Var.b = true;
                        }
                        ri1 ri1Var4 = (ri1) xm0Var.c;
                        cv cvVar = ri1Var3.a;
                        cv cvVar2 = ri1Var3.b;
                        cv cvVar3 = ri1Var4.b;
                        cv cvVar4 = ri1Var4.a;
                        if (cvVar.b(cvVar3) > 0 || cvVar4.b(cvVar2) > 0) {
                        }
                        int iB = cvVar.b(cvVar4);
                        cv cvVar5 = ri1Var4.b;
                        int iB2 = cvVar2.b(cvVar5);
                        if (iB >= 0 && iB2 <= 0) {
                            ri1Var = ri1Var3;
                        } else if (iB > 0 || iB2 < 0) {
                            if (iB >= 0) {
                                cvVar4 = cvVar;
                            }
                            if (iB2 <= 0) {
                                cvVar5 = cvVar2;
                            }
                            if (!(cvVar4.b(cvVar5) <= 0)) {
                                jj1.h(nr2.h("intersection is undefined for disconnected ranges %s and %s", ri1Var3, ri1Var4));
                                return null;
                            }
                            ri1Var = new ri1(cvVar4, cvVar5);
                        } else {
                            ri1Var = ri1Var4;
                        }
                        if (!ri1Var.a.equals(ri1Var.b)) {
                            jj1.h(nr2.h("Overlapping ranges not permitted but found %s overlapping %s", ri1Var3, ri1Var4));
                            return null;
                        }
                        ri1 ri1Var5 = (ri1) xm0Var.next();
                        int iB3 = cvVar.b(ri1Var5.a);
                        int iB4 = cvVar2.b(ri1Var5.b);
                        if (iB3 > 0 || iB4 < 0) {
                            if (iB3 < 0 || iB4 > 0) {
                                if (iB3 > 0) {
                                    cvVar = ri1Var5.a;
                                }
                                if (iB4 < 0) {
                                    ri1Var3 = ri1Var5;
                                }
                                ri1Var5 = new ri1(cvVar, ri1Var3.b);
                            }
                            ri1Var3 = ri1Var5;
                        }
                        break;
                    }
                    builder.add(ri1Var3);
                }
                break;
            case 1:
                return ((ImmutableList.Builder) obj).build();
            case 2:
                return ((ImmutableSet.Builder) obj).build();
            case 3:
                return ((ImmutableMap.Builder) obj).buildOrThrow();
            default:
                return ImmutableMap.copyOf((Map) obj);
        }
    }
}
