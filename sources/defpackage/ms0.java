package defpackage;

import java.io.Serializable;
import java.util.AbstractMap;
import java.util.Comparator;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ms0 extends AbstractMap implements Serializable {
    public static final u6 i = new u6(4);
    public final boolean b;
    public ls0 c;
    public final ls0 f;
    public ks0 g;
    public ks0 h;
    public int d = 0;
    public int e = 0;
    public final Comparator a = i;

    public ms0(boolean z) {
        this.b = z;
        this.f = new ls0(z);
    }

    public final ls0 a(Object obj, boolean z) {
        int iCompareTo;
        ls0 ls0Var;
        ls0 ls0Var2 = this.c;
        u6 u6Var = i;
        Comparator comparator = this.a;
        if (ls0Var2 != null) {
            Comparable comparable = comparator == u6Var ? (Comparable) obj : null;
            while (true) {
                Object obj2 = ls0Var2.f;
                iCompareTo = comparable != null ? comparable.compareTo(obj2) : comparator.compare(obj, obj2);
                if (iCompareTo == 0) {
                    return ls0Var2;
                }
                ls0 ls0Var3 = iCompareTo < 0 ? ls0Var2.b : ls0Var2.c;
                if (ls0Var3 == null) {
                    break;
                }
                ls0Var2 = ls0Var3;
            }
        } else {
            iCompareTo = 0;
        }
        ls0 ls0Var4 = ls0Var2;
        if (!z) {
            return null;
        }
        ls0 ls0Var5 = this.f;
        if (ls0Var4 != null) {
            ls0Var = new ls0(this.b, ls0Var4, obj, ls0Var5, ls0Var5.e);
            if (iCompareTo < 0) {
                ls0Var4.b = ls0Var;
            } else {
                ls0Var4.c = ls0Var;
            }
            b(ls0Var4, true);
        } else {
            if (comparator == u6Var && !(obj instanceof Comparable)) {
                throw new ClassCastException(obj.getClass().getName().concat(" is not Comparable"));
            }
            ls0Var = new ls0(this.b, ls0Var4, obj, ls0Var5, ls0Var5.e);
            this.c = ls0Var;
        }
        this.d++;
        this.e++;
        return ls0Var;
    }

    public final void b(ls0 ls0Var, boolean z) {
        while (ls0Var != null) {
            ls0 ls0Var2 = ls0Var.b;
            ls0 ls0Var3 = ls0Var.c;
            int i2 = ls0Var2 != null ? ls0Var2.i : 0;
            int i3 = ls0Var3 != null ? ls0Var3.i : 0;
            int i4 = i2 - i3;
            if (i4 == -2) {
                ls0 ls0Var4 = ls0Var3.b;
                ls0 ls0Var5 = ls0Var3.c;
                int i5 = (ls0Var4 != null ? ls0Var4.i : 0) - (ls0Var5 != null ? ls0Var5.i : 0);
                if (i5 == -1 || (i5 == 0 && !z)) {
                    e(ls0Var);
                } else {
                    f(ls0Var3);
                    e(ls0Var);
                }
                if (z) {
                    return;
                }
            } else if (i4 == 2) {
                ls0 ls0Var6 = ls0Var2.b;
                ls0 ls0Var7 = ls0Var2.c;
                int i6 = (ls0Var6 != null ? ls0Var6.i : 0) - (ls0Var7 != null ? ls0Var7.i : 0);
                if (i6 == 1 || (i6 == 0 && !z)) {
                    f(ls0Var);
                } else {
                    e(ls0Var2);
                    f(ls0Var);
                }
                if (z) {
                    return;
                }
            } else if (i4 == 0) {
                ls0Var.i = i2 + 1;
                if (z) {
                    return;
                }
            } else {
                ls0Var.i = Math.max(i2, i3) + 1;
                if (!z) {
                    return;
                }
            }
            ls0Var = ls0Var.a;
        }
    }

    public final void c(ls0 ls0Var, boolean z) {
        ls0 ls0Var2;
        ls0 ls0Var3;
        int i2;
        if (z) {
            ls0 ls0Var4 = ls0Var.e;
            ls0Var4.d = ls0Var.d;
            ls0Var.d.e = ls0Var4;
        }
        ls0 ls0Var5 = ls0Var.b;
        ls0 ls0Var6 = ls0Var.c;
        ls0 ls0Var7 = ls0Var.a;
        int i3 = 0;
        if (ls0Var5 == null || ls0Var6 == null) {
            if (ls0Var5 != null) {
                d(ls0Var, ls0Var5);
                ls0Var.b = null;
            } else if (ls0Var6 != null) {
                d(ls0Var, ls0Var6);
                ls0Var.c = null;
            } else {
                d(ls0Var, null);
            }
            b(ls0Var7, false);
            this.d--;
            this.e++;
            return;
        }
        if (ls0Var5.i > ls0Var6.i) {
            ls0 ls0Var8 = ls0Var5.c;
            while (true) {
                ls0 ls0Var9 = ls0Var8;
                ls0Var3 = ls0Var5;
                ls0Var5 = ls0Var9;
                if (ls0Var5 == null) {
                    break;
                } else {
                    ls0Var8 = ls0Var5.c;
                }
            }
        } else {
            ls0 ls0Var10 = ls0Var6.b;
            while (true) {
                ls0Var2 = ls0Var6;
                ls0Var6 = ls0Var10;
                if (ls0Var6 == null) {
                    break;
                } else {
                    ls0Var10 = ls0Var6.b;
                }
            }
            ls0Var3 = ls0Var2;
        }
        c(ls0Var3, false);
        ls0 ls0Var11 = ls0Var.b;
        if (ls0Var11 != null) {
            i2 = ls0Var11.i;
            ls0Var3.b = ls0Var11;
            ls0Var11.a = ls0Var3;
            ls0Var.b = null;
        } else {
            i2 = 0;
        }
        ls0 ls0Var12 = ls0Var.c;
        if (ls0Var12 != null) {
            i3 = ls0Var12.i;
            ls0Var3.c = ls0Var12;
            ls0Var12.a = ls0Var3;
            ls0Var.c = null;
        }
        ls0Var3.i = Math.max(i2, i3) + 1;
        d(ls0Var, ls0Var3);
    }

    @Override // java.util.AbstractMap, java.util.Map
    public final void clear() {
        this.c = null;
        this.d = 0;
        this.e++;
        ls0 ls0Var = this.f;
        ls0Var.e = ls0Var;
        ls0Var.d = ls0Var;
    }

    @Override // java.util.AbstractMap, java.util.Map
    public final boolean containsKey(Object obj) {
        ls0 ls0VarA = null;
        if (obj != null) {
            try {
                ls0VarA = a(obj, false);
            } catch (ClassCastException unused) {
            }
        }
        return ls0VarA != null;
    }

    public final void d(ls0 ls0Var, ls0 ls0Var2) {
        ls0 ls0Var3 = ls0Var.a;
        ls0Var.a = null;
        if (ls0Var2 != null) {
            ls0Var2.a = ls0Var3;
        }
        if (ls0Var3 == null) {
            this.c = ls0Var2;
        } else if (ls0Var3.b == ls0Var) {
            ls0Var3.b = ls0Var2;
        } else {
            ls0Var3.c = ls0Var2;
        }
    }

    public final void e(ls0 ls0Var) {
        ls0 ls0Var2 = ls0Var.b;
        ls0 ls0Var3 = ls0Var.c;
        ls0 ls0Var4 = ls0Var3.b;
        ls0 ls0Var5 = ls0Var3.c;
        ls0Var.c = ls0Var4;
        if (ls0Var4 != null) {
            ls0Var4.a = ls0Var;
        }
        d(ls0Var, ls0Var3);
        ls0Var3.b = ls0Var;
        ls0Var.a = ls0Var3;
        int iMax = Math.max(ls0Var2 != null ? ls0Var2.i : 0, ls0Var4 != null ? ls0Var4.i : 0) + 1;
        ls0Var.i = iMax;
        ls0Var3.i = Math.max(iMax, ls0Var5 != null ? ls0Var5.i : 0) + 1;
    }

    @Override // java.util.AbstractMap, java.util.Map
    public final Set entrySet() {
        ks0 ks0Var = this.g;
        if (ks0Var != null) {
            return ks0Var;
        }
        ks0 ks0Var2 = new ks0(this, (byte) 0);
        this.g = ks0Var2;
        return ks0Var2;
    }

    public final void f(ls0 ls0Var) {
        ls0 ls0Var2 = ls0Var.b;
        ls0 ls0Var3 = ls0Var.c;
        ls0 ls0Var4 = ls0Var2.b;
        ls0 ls0Var5 = ls0Var2.c;
        ls0Var.b = ls0Var5;
        if (ls0Var5 != null) {
            ls0Var5.a = ls0Var;
        }
        d(ls0Var, ls0Var2);
        ls0Var2.c = ls0Var;
        ls0Var.a = ls0Var2;
        int iMax = Math.max(ls0Var3 != null ? ls0Var3.i : 0, ls0Var5 != null ? ls0Var5.i : 0) + 1;
        ls0Var.i = iMax;
        ls0Var2.i = Math.max(iMax, ls0Var4 != null ? ls0Var4.i : 0) + 1;
    }

    @Override // java.util.AbstractMap, java.util.Map
    public final Object get(Object obj) {
        ls0 ls0VarA;
        if (obj != null) {
            try {
                ls0VarA = a(obj, false);
            } catch (ClassCastException unused) {
                ls0VarA = null;
            }
        } else {
            ls0VarA = null;
        }
        if (ls0VarA != null) {
            return ls0VarA.h;
        }
        return null;
    }

    @Override // java.util.AbstractMap, java.util.Map
    public final Set keySet() {
        ks0 ks0Var = this.h;
        if (ks0Var != null) {
            return ks0Var;
        }
        ks0 ks0Var2 = new ks0(this, (byte) 1);
        this.h = ks0Var2;
        return ks0Var2;
    }

    @Override // java.util.AbstractMap, java.util.Map
    public final Object put(Object obj, Object obj2) {
        if (obj == null) {
            cs.h("key == null");
            return null;
        }
        if (obj2 == null && !this.b) {
            cs.h("value == null");
            return null;
        }
        ls0 ls0VarA = a(obj, true);
        Object obj3 = ls0VarA.h;
        ls0VarA.h = obj2;
        return obj3;
    }

    @Override // java.util.AbstractMap, java.util.Map
    public final Object remove(Object obj) {
        ls0 ls0VarA;
        if (obj != null) {
            try {
                ls0VarA = a(obj, false);
            } catch (ClassCastException unused) {
                ls0VarA = null;
            }
        } else {
            ls0VarA = null;
        }
        if (ls0VarA != null) {
            c(ls0VarA, true);
        }
        if (ls0VarA != null) {
            return ls0VarA.h;
        }
        return null;
    }

    @Override // java.util.AbstractMap, java.util.Map
    public final int size() {
        return this.d;
    }
}
