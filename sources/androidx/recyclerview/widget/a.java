package androidx.recyclerview.widget;

import defpackage.gc1;
import defpackage.jj1;
import defpackage.k11;
import defpackage.v20;
import defpackage.w3;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a {
    public final l0 d;
    public final gc1 a = new gc1(30);
    public final ArrayList b = new ArrayList();
    public final ArrayList c = new ArrayList();
    public int f = 0;
    public final k11 e = new k11(this, 2);

    public a(l0 l0Var) {
        this.d = l0Var;
    }

    public final boolean a(int i) {
        ArrayList arrayList = this.c;
        int size = arrayList.size();
        for (int i2 = 0; i2 < size; i2++) {
            w3 w3Var = (w3) arrayList.get(i2);
            byte b = w3Var.a;
            if (b != 8) {
                if (b == 1) {
                    int i3 = w3Var.b;
                    int i4 = w3Var.d + i3;
                    while (i3 < i4) {
                        if (f(i3, i2 + 1) == i) {
                            return true;
                        }
                        i3++;
                    }
                } else {
                    continue;
                }
            } else {
                if (f(w3Var.d, i2 + 1) == i) {
                    return true;
                }
            }
        }
        return false;
    }

    public final void b() {
        ArrayList arrayList = this.c;
        int size = arrayList.size();
        for (int i = 0; i < size; i++) {
            this.d.a((w3) arrayList.get(i));
        }
        k(arrayList);
        this.f = 0;
    }

    public final void c() {
        l0 l0Var = this.d;
        RecyclerView recyclerView = l0Var.a;
        b();
        ArrayList arrayList = this.b;
        int size = arrayList.size();
        for (int i = 0; i < size; i++) {
            w3 w3Var = (w3) arrayList.get(i);
            byte b = w3Var.a;
            if (b == 1) {
                l0Var.a(w3Var);
                recyclerView.offsetPositionRecordsForInsert(w3Var.b, w3Var.d);
                recyclerView.mItemsAddedOrRemoved = true;
            } else if (b == 2) {
                l0Var.a(w3Var);
                int i2 = w3Var.b;
                int i3 = w3Var.d;
                recyclerView.offsetPositionRecordsForRemove(i2, i3, true);
                recyclerView.mItemsAddedOrRemoved = true;
                recyclerView.mState.d += i3;
            } else if (b == 4) {
                l0Var.a(w3Var);
                recyclerView.viewRangeUpdate(w3Var.b, w3Var.d, w3Var.c);
                recyclerView.mItemsChanged = true;
            } else if (b == 8) {
                l0Var.a(w3Var);
                recyclerView.offsetPositionRecordsForMove(w3Var.b, w3Var.d);
                recyclerView.mItemsAddedOrRemoved = true;
            }
        }
        k(arrayList);
        this.f = 0;
    }

    public final void d(w3 w3Var) {
        int i;
        gc1 gc1Var;
        byte b = w3Var.a;
        if (b == 1 || b == 8) {
            jj1.h("should not dispatch add or move for pre layout");
            return;
        }
        int iL = l(w3Var.b, b);
        int i2 = w3Var.b;
        byte b2 = w3Var.a;
        if (b2 == 2) {
            i = 0;
        } else {
            if (b2 != 4) {
                v20.k(w3Var, "op should be remove or update.");
                return;
            }
            i = 1;
        }
        int i3 = 1;
        int i4 = 1;
        while (true) {
            int i5 = w3Var.d;
            gc1Var = this.a;
            if (i3 >= i5) {
                break;
            }
            int iL2 = l((i * i3) + w3Var.b, w3Var.a);
            byte b3 = w3Var.a;
            if (b3 == 2 ? iL2 != iL : !(b3 == 4 && iL2 == iL + 1)) {
                w3 w3VarH = h(w3Var.c, b3, iL, i4);
                e(w3VarH, i2);
                w3VarH.c = null;
                gc1Var.a(w3VarH);
                if (w3Var.a == 4) {
                    i2 += i4;
                }
                i4 = 1;
                iL = iL2;
            } else {
                i4++;
            }
            i3++;
        }
        Object obj = w3Var.c;
        w3Var.c = null;
        gc1Var.a(w3Var);
        if (i4 > 0) {
            w3 w3VarH2 = h(obj, w3Var.a, iL, i4);
            e(w3VarH2, i2);
            w3VarH2.c = null;
            gc1Var.a(w3VarH2);
        }
    }

    public final void e(w3 w3Var, int i) {
        l0 l0Var = this.d;
        RecyclerView recyclerView = l0Var.a;
        l0Var.a(w3Var);
        byte b = w3Var.a;
        if (b != 2) {
            if (b != 4) {
                jj1.h("only remove and update ops can be dispatched in first pass");
                return;
            } else {
                recyclerView.viewRangeUpdate(i, w3Var.d, w3Var.c);
                recyclerView.mItemsChanged = true;
                return;
            }
        }
        int i2 = w3Var.d;
        recyclerView.offsetPositionRecordsForRemove(i, i2, true);
        recyclerView.mItemsAddedOrRemoved = true;
        recyclerView.mState.d += i2;
    }

    public final int f(int i, int i2) {
        ArrayList arrayList = this.c;
        int size = arrayList.size();
        while (i2 < size) {
            w3 w3Var = (w3) arrayList.get(i2);
            byte b = w3Var.a;
            int i3 = w3Var.b;
            if (b == 8) {
                if (i3 == i) {
                    i = w3Var.d;
                } else {
                    if (i3 < i) {
                        i--;
                    }
                    if (w3Var.d <= i) {
                        i++;
                    }
                }
            } else if (i3 > i) {
                continue;
            } else if (b == 2) {
                int i4 = w3Var.d;
                if (i < i3 + i4) {
                    return -1;
                }
                i -= i4;
            } else if (b == 1) {
                i += w3Var.d;
            }
            i2++;
        }
        return i;
    }

    public final boolean g() {
        return this.b.size() > 0;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final w3 h(Object obj, int i, int i2, int i3) {
        w3 w3Var = (w3) this.a.b();
        if (w3Var != null) {
            w3Var.a = i;
            w3Var.b = i2;
            w3Var.d = i3;
            w3Var.c = obj;
            return w3Var;
        }
        w3 w3Var2 = new w3();
        w3Var2.a = i;
        w3Var2.b = i2;
        w3Var2.d = i3;
        w3Var2.c = obj;
        return w3Var2;
    }

    public final void i(w3 w3Var) {
        RecyclerView recyclerView = this.d.a;
        this.c.add(w3Var);
        byte b = w3Var.a;
        if (b == 1) {
            recyclerView.offsetPositionRecordsForInsert(w3Var.b, w3Var.d);
            recyclerView.mItemsAddedOrRemoved = true;
            return;
        }
        if (b == 2) {
            recyclerView.offsetPositionRecordsForRemove(w3Var.b, w3Var.d, false);
            recyclerView.mItemsAddedOrRemoved = true;
        } else if (b == 4) {
            recyclerView.viewRangeUpdate(w3Var.b, w3Var.d, w3Var.c);
            recyclerView.mItemsChanged = true;
        } else if (b != 8) {
            v20.k(w3Var, "Unknown update op type for ");
        } else {
            recyclerView.offsetPositionRecordsForMove(w3Var.b, w3Var.d);
            recyclerView.mItemsAddedOrRemoved = true;
        }
    }

    /* JADX WARN: Code duplicated, block: B:102:0x0183  */
    /* JADX WARN: Code duplicated, block: B:103:0x0187  */
    /* JADX WARN: Code duplicated, block: B:184:0x009e A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:185:0x011b A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:188:0x010e A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:189:0x018c A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:198:0x0002 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:202:0x0002 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:29:0x006a  */
    /* JADX WARN: Code duplicated, block: B:30:0x006f  */
    /* JADX WARN: Code duplicated, block: B:32:0x0074  */
    /* JADX WARN: Code duplicated, block: B:36:0x008b  */
    /* JADX WARN: Code duplicated, block: B:37:0x008f  */
    /* JADX WARN: Code duplicated, block: B:39:0x0099  */
    /* JADX WARN: Code duplicated, block: B:74:0x011d  */
    /* JADX WARN: Code duplicated, block: B:75:0x011f  */
    /* JADX WARN: Code duplicated, block: B:77:0x0125  */
    /* JADX WARN: Code duplicated, block: B:80:0x0130  */
    /* JADX WARN: Code duplicated, block: B:83:0x013b  */
    /* JADX WARN: Code duplicated, block: B:86:0x0146  */
    /* JADX WARN: Code duplicated, block: B:87:0x014c  */
    /* JADX WARN: Code duplicated, block: B:88:0x014e  */
    /* JADX WARN: Code duplicated, block: B:90:0x0154  */
    /* JADX WARN: Code duplicated, block: B:93:0x015f  */
    /* JADX WARN: Code duplicated, block: B:96:0x016a  */
    /* JADX WARN: Code duplicated, block: B:99:0x0175  */
    public final void j() {
        ArrayList arrayList;
        byte b;
        byte b2;
        byte b3;
        byte b4;
        byte b5;
        w3 w3VarH;
        int i;
        int i2;
        int i3;
        w3 w3VarH2;
        boolean z;
        boolean z2;
        Object obj;
        w3 w3Var;
        int i4;
        int i5;
        int i6;
        int i7;
        int i8;
        int i9;
        int i10;
        int i11;
        while (true) {
            arrayList = this.b;
            b = 1;
            int size = arrayList.size() - 1;
            boolean z3 = false;
            while (true) {
                b2 = 8;
                if (size < 0) {
                    size = -1;
                    break;
                }
                if (((w3) arrayList.get(size)).a != 8) {
                    z3 = true;
                } else if (z3) {
                    break;
                }
                size--;
            }
            if (size == -1) {
                break;
            }
            int i12 = size + 1;
            a aVar = (a) this.e.b;
            gc1 gc1Var = aVar.a;
            w3 w3Var2 = (w3) arrayList.get(size);
            w3 w3Var3 = (w3) arrayList.get(i12);
            byte b6 = w3Var3.a;
            if (b6 == 1) {
                int i13 = w3Var2.d;
                int i14 = w3Var3.b;
                int i15 = i13 < i14 ? -1 : 0;
                int i16 = w3Var2.b;
                if (i16 < i14) {
                    i15++;
                }
                if (i14 <= i16) {
                    w3Var2.b = i16 + w3Var3.d;
                }
                int i17 = w3Var3.b;
                if (i17 <= i13) {
                    w3Var2.d = i13 + w3Var3.d;
                }
                w3Var3.b = i17 + i15;
                arrayList.set(size, w3Var3);
                arrayList.set(i12, w3Var2);
            } else if (b6 == 2) {
                int i18 = w3Var2.b;
                int i19 = w3Var2.d;
                int i20 = w3Var3.b;
                if (i18 < i19) {
                    z2 = i20 == i18 && w3Var3.d == i19 - i18;
                    z = false;
                } else if (i20 == i19 + 1 && w3Var3.d == i18 - i19) {
                    z2 = true;
                    z = true;
                } else {
                    z = true;
                    z2 = false;
                }
                if (i19 < i20) {
                    i20--;
                    w3Var3.b = i20;
                } else {
                    int i21 = w3Var3.d;
                    if (i19 < i20 + i21) {
                        w3Var3.d = i21 - 1;
                        w3Var2.a = (byte) 2;
                        w3Var2.d = 1;
                        if (w3Var3.d == 0) {
                            arrayList.remove(i12);
                            w3Var3.c = null;
                            gc1Var.a(w3Var3);
                        }
                    }
                }
                int i22 = w3Var2.b;
                if (i22 <= i20) {
                    w3Var3.b = i20 + 1;
                } else {
                    int i23 = i20 + w3Var3.d;
                    if (i22 < i23) {
                        obj = null;
                        w3 w3VarH3 = aVar.h(null, 2, i22 + 1, i23 - i22);
                        w3Var3.d = w3Var2.b - w3Var3.b;
                        w3Var = w3VarH3;
                    }
                    if (z2) {
                        arrayList.set(size, w3Var3);
                        arrayList.remove(i12);
                        w3Var2.c = obj;
                        gc1Var.a(w3Var2);
                    } else {
                        if (z) {
                            if (w3Var != null) {
                                i10 = w3Var2.b;
                                if (i10 > w3Var.b) {
                                    w3Var2.b = i10 - w3Var.d;
                                }
                                i11 = w3Var2.d;
                                if (i11 > w3Var.b) {
                                    w3Var2.d = i11 - w3Var.d;
                                }
                            }
                            i8 = w3Var2.b;
                            if (i8 > w3Var3.b) {
                                w3Var2.b = i8 - w3Var3.d;
                            }
                            i9 = w3Var2.d;
                            if (i9 > w3Var3.b) {
                                w3Var2.d = i9 - w3Var3.d;
                            }
                        } else {
                            if (w3Var != null) {
                                i6 = w3Var2.b;
                                if (i6 >= w3Var.b) {
                                    w3Var2.b = i6 - w3Var.d;
                                }
                                i7 = w3Var2.d;
                                if (i7 >= w3Var.b) {
                                    w3Var2.d = i7 - w3Var.d;
                                }
                            }
                            i4 = w3Var2.b;
                            if (i4 >= w3Var3.b) {
                                w3Var2.b = i4 - w3Var3.d;
                            }
                            i5 = w3Var2.d;
                            if (i5 >= w3Var3.b) {
                                w3Var2.d = i5 - w3Var3.d;
                            }
                        }
                        arrayList.set(size, w3Var3);
                        if (w3Var2.b != w3Var2.d) {
                            arrayList.set(i12, w3Var2);
                        } else {
                            arrayList.remove(i12);
                        }
                        if (w3Var != null) {
                            arrayList.add(size, w3Var);
                        }
                    }
                }
                obj = null;
                w3Var = null;
                if (z2) {
                    arrayList.set(size, w3Var3);
                    arrayList.remove(i12);
                    w3Var2.c = obj;
                    gc1Var.a(w3Var2);
                } else {
                    if (z) {
                        if (w3Var != null) {
                            i10 = w3Var2.b;
                            if (i10 > w3Var.b) {
                                w3Var2.b = i10 - w3Var.d;
                            }
                            i11 = w3Var2.d;
                            if (i11 > w3Var.b) {
                                w3Var2.d = i11 - w3Var.d;
                            }
                        }
                        i8 = w3Var2.b;
                        if (i8 > w3Var3.b) {
                            w3Var2.b = i8 - w3Var3.d;
                        }
                        i9 = w3Var2.d;
                        if (i9 > w3Var3.b) {
                            w3Var2.d = i9 - w3Var3.d;
                        }
                    } else {
                        if (w3Var != null) {
                            i6 = w3Var2.b;
                            if (i6 >= w3Var.b) {
                                w3Var2.b = i6 - w3Var.d;
                            }
                            i7 = w3Var2.d;
                            if (i7 >= w3Var.b) {
                                w3Var2.d = i7 - w3Var.d;
                            }
                        }
                        i4 = w3Var2.b;
                        if (i4 >= w3Var3.b) {
                            w3Var2.b = i4 - w3Var3.d;
                        }
                        i5 = w3Var2.d;
                        if (i5 >= w3Var3.b) {
                            w3Var2.d = i5 - w3Var3.d;
                        }
                    }
                    arrayList.set(size, w3Var3);
                    if (w3Var2.b != w3Var2.d) {
                        arrayList.set(i12, w3Var2);
                    } else {
                        arrayList.remove(i12);
                    }
                    if (w3Var != null) {
                        arrayList.add(size, w3Var);
                    }
                }
            } else if (b6 == 4) {
                int i24 = w3Var2.d;
                int i25 = w3Var3.b;
                if (i24 < i25) {
                    w3Var3.b = i25 - 1;
                } else {
                    int i26 = w3Var3.d;
                    if (i24 < i25 + i26) {
                        w3Var3.d = i26 - 1;
                        w3VarH = aVar.h(w3Var3.c, 4, w3Var2.b, 1);
                    }
                    i = w3Var2.b;
                    i2 = w3Var3.b;
                    if (i <= i2) {
                        w3Var3.b = i2 + 1;
                    } else {
                        i3 = i2 + w3Var3.d;
                        if (i < i3) {
                            int i27 = i3 - i;
                            w3VarH2 = aVar.h(w3Var3.c, 4, i + 1, i27);
                            w3Var3.d -= i27;
                        }
                        arrayList.set(i12, w3Var2);
                        if (w3Var3.d > 0) {
                            arrayList.set(size, w3Var3);
                        } else {
                            arrayList.remove(size);
                            w3Var3.c = null;
                            gc1Var.a(w3Var3);
                        }
                        if (w3VarH != null) {
                            arrayList.add(size, w3VarH);
                        }
                        if (w3VarH2 != null) {
                            arrayList.add(size, w3VarH2);
                        }
                    }
                    w3VarH2 = null;
                    arrayList.set(i12, w3Var2);
                    if (w3Var3.d > 0) {
                        arrayList.set(size, w3Var3);
                    } else {
                        arrayList.remove(size);
                        w3Var3.c = null;
                        gc1Var.a(w3Var3);
                    }
                    if (w3VarH != null) {
                        arrayList.add(size, w3VarH);
                    }
                    if (w3VarH2 != null) {
                        arrayList.add(size, w3VarH2);
                    }
                }
                w3VarH = null;
                i = w3Var2.b;
                i2 = w3Var3.b;
                if (i <= i2) {
                    w3Var3.b = i2 + 1;
                } else {
                    i3 = i2 + w3Var3.d;
                    if (i < i3) {
                        int i28 = i3 - i;
                        w3VarH2 = aVar.h(w3Var3.c, 4, i + 1, i28);
                        w3Var3.d -= i28;
                    }
                    arrayList.set(i12, w3Var2);
                    if (w3Var3.d > 0) {
                        arrayList.set(size, w3Var3);
                    } else {
                        arrayList.remove(size);
                        w3Var3.c = null;
                        gc1Var.a(w3Var3);
                    }
                    if (w3VarH != null) {
                        arrayList.add(size, w3VarH);
                    }
                    if (w3VarH2 != null) {
                        arrayList.add(size, w3VarH2);
                    }
                }
                w3VarH2 = null;
                arrayList.set(i12, w3Var2);
                if (w3Var3.d > 0) {
                    arrayList.set(size, w3Var3);
                } else {
                    arrayList.remove(size);
                    w3Var3.c = null;
                    gc1Var.a(w3Var3);
                }
                if (w3VarH != null) {
                    arrayList.add(size, w3VarH);
                }
                if (w3VarH2 != null) {
                    arrayList.add(size, w3VarH2);
                }
            }
        }
        int size2 = arrayList.size();
        int i29 = 0;
        while (i29 < size2) {
            w3 w3VarH4 = (w3) arrayList.get(i29);
            byte b7 = w3VarH4.a;
            if (b7 != b) {
                gc1 gc1Var2 = this.a;
                l0 l0Var = this.d;
                if (b7 != 2) {
                    if (b7 == 4) {
                        int i30 = w3VarH4.b;
                        int i31 = w3VarH4.d + i30;
                        byte b8 = -1;
                        int i32 = i30;
                        int i33 = 0;
                        while (i30 < i31) {
                            if (l0Var.b(i30) != null || a(i30)) {
                                if (b8 == 0) {
                                    d(h(w3VarH4.c, 4, i32, i33));
                                    i32 = i30;
                                    i33 = 0;
                                }
                                b8 = b;
                            } else {
                                if (b8 == b) {
                                    i(h(w3VarH4.c, 4, i32, i33));
                                    i32 = i30;
                                    i33 = 0;
                                }
                                b8 = 0;
                            }
                            i33 += b;
                            i30++;
                        }
                        if (i33 != w3VarH4.d) {
                            Object obj2 = w3VarH4.c;
                            w3VarH4.c = null;
                            gc1Var2.a(w3VarH4);
                            w3VarH4 = h(obj2, 4, i32, i33);
                        }
                        if (b8 == 0) {
                            d(w3VarH4);
                        } else {
                            i(w3VarH4);
                        }
                    } else if (b7 == b2) {
                        i(w3VarH4);
                    }
                    b3 = b;
                } else {
                    int i34 = w3VarH4.b;
                    int i35 = w3VarH4.d + i34;
                    int i36 = i34;
                    byte b9 = -1;
                    int i37 = 0;
                    while (i36 < i35) {
                        if (l0Var.b(i36) != null || a(i36)) {
                            b4 = b;
                            if (b9 == 0) {
                                d(h(null, 2, i34, i37));
                                b5 = b4;
                            } else {
                                b5 = 0;
                            }
                            b9 = b4;
                        } else {
                            b4 = b;
                            if (b9 == b) {
                                i(h(null, 2, i34, i37));
                                b5 = b4;
                            } else {
                                b5 = 0;
                            }
                            b9 = 0;
                        }
                        if (b5 != 0) {
                            i36 -= i37;
                            i35 -= i37;
                            i37 = b4;
                        } else {
                            i37++;
                        }
                        i36++;
                        b = b4;
                    }
                    b3 = b;
                    if (i37 != w3VarH4.d) {
                        w3VarH4.c = null;
                        gc1Var2.a(w3VarH4);
                        w3VarH4 = h(null, 2, i34, i37);
                    }
                    if (b9 == 0) {
                        d(w3VarH4);
                    } else {
                        i(w3VarH4);
                    }
                }
            } else {
                b3 = b;
                i(w3VarH4);
            }
            i29++;
            b = b3;
            b2 = 8;
        }
        arrayList.clear();
    }

    public final void k(ArrayList arrayList) {
        int size = arrayList.size();
        for (int i = 0; i < size; i++) {
            w3 w3Var = (w3) arrayList.get(i);
            w3Var.c = null;
            this.a.a(w3Var);
        }
        arrayList.clear();
    }

    public final int l(int i, int i2) {
        int i3;
        int i4;
        ArrayList arrayList = this.c;
        for (int size = arrayList.size() - 1; size >= 0; size--) {
            w3 w3Var = (w3) arrayList.get(size);
            byte b = w3Var.a;
            int i5 = w3Var.b;
            if (b == 8) {
                int i6 = w3Var.d;
                if (i5 < i6) {
                    i4 = i6;
                    i3 = i5;
                } else {
                    i3 = i6;
                    i4 = i5;
                }
                if (i < i3 || i > i4) {
                    if (i < i5) {
                        if (i2 == 1) {
                            w3Var.b = i5 + 1;
                            w3Var.d = i6 + 1;
                        } else if (i2 == 2) {
                            w3Var.b = i5 - 1;
                            w3Var.d = i6 - 1;
                        }
                    }
                } else if (i3 == i5) {
                    if (i2 == 1) {
                        w3Var.d = i6 + 1;
                    } else if (i2 == 2) {
                        w3Var.d = i6 - 1;
                    }
                    i++;
                } else {
                    if (i2 == 1) {
                        w3Var.b = i5 + 1;
                    } else if (i2 == 2) {
                        w3Var.b = i5 - 1;
                    }
                    i--;
                }
            } else if (i5 <= i) {
                if (b == 1) {
                    i -= w3Var.d;
                } else if (b == 2) {
                    i += w3Var.d;
                }
            } else if (i2 == 1) {
                w3Var.b = i5 + 1;
            } else if (i2 == 2) {
                w3Var.b = i5 - 1;
            }
        }
        for (int size2 = arrayList.size() - 1; size2 >= 0; size2--) {
            w3 w3Var2 = (w3) arrayList.get(size2);
            byte b2 = w3Var2.a;
            int i7 = w3Var2.d;
            gc1 gc1Var = this.a;
            if (b2 == 8) {
                if (i7 == w3Var2.b || i7 < 0) {
                    arrayList.remove(size2);
                    w3Var2.c = null;
                    gc1Var.a(w3Var2);
                }
            } else if (i7 <= 0) {
                arrayList.remove(size2);
                w3Var2.c = null;
                gc1Var.a(w3Var2);
            }
        }
        return i;
    }
}
