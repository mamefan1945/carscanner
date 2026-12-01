package defpackage;

import java.util.AbstractSet;
import java.util.Iterator;
import java.util.Map;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ks0 extends AbstractSet {
    public final /* synthetic */ byte a;
    public final /* synthetic */ ms0 b;

    public /* synthetic */ ks0(ms0 ms0Var, byte b) {
        this.a = b;
        this.b = ms0Var;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.Set
    public final void clear() {
        byte b = this.a;
        ms0 ms0Var = this.b;
        switch (b) {
            case 0:
                ms0Var.clear();
                break;
            default:
                ms0Var.clear();
                break;
        }
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.Set
    public final boolean contains(Object obj) {
        ls0 ls0VarA;
        byte b = this.a;
        ms0 ms0Var = this.b;
        switch (b) {
            case 0:
                if (!(obj instanceof Map.Entry)) {
                    return false;
                }
                Map.Entry entry = (Map.Entry) obj;
                Object key = entry.getKey();
                ls0 ls0Var = null;
                if (key != null) {
                    try {
                        ls0VarA = ms0Var.a(key, false);
                    } catch (ClassCastException unused) {
                        ls0VarA = null;
                    }
                    break;
                } else {
                    ls0VarA = null;
                }
                if (ls0VarA != null && Objects.equals(ls0VarA.h, entry.getValue())) {
                    ls0Var = ls0VarA;
                }
                return ls0Var != null;
            default:
                return ms0Var.containsKey(obj);
        }
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.lang.Iterable, java.util.Set
    public final Iterator iterator() {
        byte b = this.a;
        ms0 ms0Var = this.b;
        switch (b) {
            case 0:
                return new js0(ms0Var, (byte) 0);
            default:
                return new js0(ms0Var, (byte) 1);
        }
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.Set
    public final boolean remove(Object obj) {
        ls0 ls0VarA;
        byte b = this.a;
        ls0 ls0VarA2 = null;
        ms0 ms0Var = this.b;
        switch (b) {
            case 0:
                if (!(obj instanceof Map.Entry)) {
                    return false;
                }
                Map.Entry entry = (Map.Entry) obj;
                Object key = entry.getKey();
                if (key != null) {
                    try {
                        ls0VarA = ms0Var.a(key, false);
                    } catch (ClassCastException unused) {
                        ls0VarA = null;
                    }
                    break;
                } else {
                    ls0VarA = null;
                }
                if (ls0VarA != null && Objects.equals(ls0VarA.h, entry.getValue())) {
                    ls0VarA2 = ls0VarA;
                }
                if (ls0VarA2 == null) {
                    return false;
                }
                ms0Var.c(ls0VarA2, true);
                return true;
            default:
                if (obj != null) {
                    try {
                        ls0VarA2 = ms0Var.a(obj, false);
                        break;
                    } catch (ClassCastException unused2) {
                    }
                }
                if (ls0VarA2 != null) {
                    ms0Var.c(ls0VarA2, true);
                }
                return ls0VarA2 != null;
        }
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.Set
    public final int size() {
        byte b = this.a;
        ms0 ms0Var = this.b;
        switch (b) {
            case 0:
                break;
        }
        return ms0Var.d;
    }
}
