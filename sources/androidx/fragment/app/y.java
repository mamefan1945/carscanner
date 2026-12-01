package androidx.fragment.app;

import defpackage.ad0;
import defpackage.b2;
import defpackage.vd0;
import defpackage.xd;
import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class y implements ad0 {
    public final String a;
    public final /* synthetic */ FragmentManager b;

    public y(FragmentManager fragmentManager, String str) {
        this.b = fragmentManager;
        this.a = str;
    }

    /* JADX WARN: Code duplicated, block: B:34:0x00a8  */
    @Override // defpackage.ad0
    public final boolean a(ArrayList arrayList, ArrayList arrayList2) throws Throwable {
        int i;
        int i2;
        FragmentManager fragmentManager = this.b;
        String str = this.a;
        int iB = fragmentManager.B(str, -1, true);
        int i3 = 0;
        if (iB < 0) {
            return false;
        }
        int i4 = iB;
        while (true) {
            Throwable th = null;
            if (i4 >= fragmentManager.d.size()) {
                HashSet hashSet = new HashSet();
                int i5 = iB;
                while (i5 < fragmentManager.d.size()) {
                    a aVar = (a) fragmentManager.d.get(i5);
                    HashSet hashSet2 = new HashSet();
                    HashSet hashSet3 = new HashSet();
                    ArrayList arrayList3 = aVar.c;
                    int size = arrayList3.size();
                    int i6 = i3;
                    while (i6 < size) {
                        Object obj = arrayList3.get(i6);
                        i6++;
                        vd0 vd0Var = (vd0) obj;
                        Fragment fragment = vd0Var.b;
                        if (fragment != null) {
                            Throwable th2 = th;
                            if (vd0Var.c) {
                                int i7 = vd0Var.a;
                                i = i5;
                                if (i7 == 1 || i7 == 2 || i7 == 8) {
                                }
                                i2 = vd0Var.a;
                                if (i2 != 1 || i2 == 2) {
                                    hashSet3.add(fragment);
                                }
                                th = th2;
                                i5 = i;
                            } else {
                                i = i5;
                            }
                            hashSet.add(fragment);
                            hashSet2.add(fragment);
                            i2 = vd0Var.a;
                            if (i2 != 1) {
                                hashSet3.add(fragment);
                            } else {
                                hashSet3.add(fragment);
                            }
                            th = th2;
                            i5 = i;
                        }
                    }
                    int i8 = i5;
                    Throwable th3 = th;
                    hashSet2.removeAll(hashSet3);
                    if (!hashSet2.isEmpty()) {
                        StringBuilder sbV = b2.v("saveBackStack(\"", str, "\") must be self contained and not reference fragments from non-saved FragmentTransactions. Found reference to fragment");
                        sbV.append(hashSet2.size() == 1 ? " " + hashSet2.iterator().next() : "s " + hashSet2);
                        sbV.append(" in ");
                        sbV.append(aVar);
                        sbV.append(" that were previously added to the FragmentManager through a separate FragmentTransaction.");
                        fragmentManager.Z(new IllegalArgumentException(sbV.toString()));
                        throw th3;
                    }
                    i5 = i8 + 1;
                    th = th3;
                    i3 = 0;
                }
                Throwable th4 = th;
                ArrayDeque arrayDeque = new ArrayDeque(hashSet);
                while (!arrayDeque.isEmpty()) {
                    Fragment fragment2 = (Fragment) arrayDeque.removeFirst();
                    if (fragment2.mRetainInstance) {
                        StringBuilder sbV2 = b2.v("saveBackStack(\"", str, "\") must not contain retained fragments. Found ");
                        sbV2.append(hashSet.contains(fragment2) ? "direct reference to retained " : "retained child ");
                        sbV2.append("fragment ");
                        sbV2.append(fragment2);
                        fragmentManager.Z(new IllegalArgumentException(sbV2.toString()));
                        throw th4;
                    }
                    ArrayList arrayListE = fragment2.mChildFragmentManager.c.e();
                    int size2 = arrayListE.size();
                    int i9 = 0;
                    while (i9 < size2) {
                        Object obj2 = arrayListE.get(i9);
                        i9++;
                        Fragment fragment3 = (Fragment) obj2;
                        if (fragment3 != null) {
                            arrayDeque.addLast(fragment3);
                        }
                    }
                }
                ArrayList arrayList4 = new ArrayList();
                Iterator it = hashSet.iterator();
                while (it.hasNext()) {
                    arrayList4.add(((Fragment) it.next()).mWho);
                }
                ArrayList arrayList5 = new ArrayList(fragmentManager.d.size() - iB);
                for (int i10 = iB; i10 < fragmentManager.d.size(); i10++) {
                    arrayList5.add(th4);
                }
                xd xdVar = new xd(arrayList4, arrayList5);
                for (int size3 = fragmentManager.d.size() - 1; size3 >= iB; size3--) {
                    a aVar2 = (a) fragmentManager.d.remove(size3);
                    a aVar3 = new a(aVar2);
                    aVar3.f();
                    arrayList5.set(size3 - iB, new b(aVar3));
                    aVar2.w = true;
                    arrayList.add(aVar2);
                    arrayList2.add(Boolean.TRUE);
                }
                fragmentManager.l.put(str, xdVar);
                return true;
            }
            a aVar4 = (a) fragmentManager.d.get(i4);
            if (!aVar4.r) {
                fragmentManager.Z(new IllegalArgumentException("saveBackStack(\"" + str + "\") included FragmentTransactions must use setReorderingAllowed(true) to ensure that the back stack can be restored as an atomic operation. Found " + aVar4 + " that did not use setReorderingAllowed(true)."));
                throw null;
            }
            i4++;
        }
    }
}
