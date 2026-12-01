package com.bumptech.glide.load.engine.bitmap_recycle;

import defpackage.eh0;
import java.util.ArrayList;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a {
    public final eh0 a = new eh0(null);
    public final HashMap b = new HashMap();

    public final Object a(Poolable poolable) {
        HashMap map = this.b;
        eh0 eh0Var = (eh0) map.get(poolable);
        if (eh0Var == null) {
            eh0Var = new eh0(poolable);
            map.put(poolable, eh0Var);
        } else {
            poolable.a();
        }
        eh0 eh0Var2 = eh0Var.d;
        eh0Var2.c = eh0Var.c;
        eh0Var.c.d = eh0Var2;
        eh0 eh0Var3 = this.a;
        eh0Var.d = eh0Var3;
        eh0 eh0Var4 = eh0Var3.c;
        eh0Var.c = eh0Var4;
        eh0Var4.d = eh0Var;
        eh0Var.d.c = eh0Var;
        ArrayList arrayList = eh0Var.b;
        int size = arrayList != null ? arrayList.size() : 0;
        if (size > 0) {
            return eh0Var.b.remove(size - 1);
        }
        return null;
    }

    public final void b(Poolable poolable, Object obj) {
        HashMap map = this.b;
        eh0 eh0Var = (eh0) map.get(poolable);
        if (eh0Var == null) {
            eh0Var = new eh0(poolable);
            eh0Var.d = eh0Var;
            eh0 eh0Var2 = this.a;
            eh0Var.d = eh0Var2.d;
            eh0Var.c = eh0Var2;
            eh0Var2.d = eh0Var;
            eh0Var.d.c = eh0Var;
            map.put(poolable, eh0Var);
        } else {
            poolable.a();
        }
        ArrayList arrayList = eh0Var.b;
        if (arrayList == null) {
            arrayList = new ArrayList();
            eh0Var.b = arrayList;
        }
        arrayList.add(obj);
    }

    public final Object c() {
        eh0 eh0Var = this.a;
        eh0 eh0Var2 = eh0Var.d;
        while (true) {
            boolean zEquals = eh0Var2.equals(eh0Var);
            Object obj = eh0Var2.a;
            if (zEquals) {
                return null;
            }
            ArrayList arrayList = eh0Var2.b;
            int size = arrayList != null ? arrayList.size() : 0;
            Object objRemove = size > 0 ? eh0Var2.b.remove(size - 1) : null;
            if (objRemove != null) {
                return objRemove;
            }
            eh0 eh0Var3 = eh0Var2.d;
            eh0Var3.c = eh0Var2.c;
            eh0Var2.c.d = eh0Var3;
            this.b.remove(obj);
            ((Poolable) obj).a();
            eh0Var2 = eh0Var2.d;
        }
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("GroupedLinkedMap( ");
        eh0 eh0Var = this.a;
        eh0 eh0Var2 = eh0Var.c;
        boolean z = false;
        while (!eh0Var2.equals(eh0Var)) {
            sb.append('{');
            sb.append(eh0Var2.a);
            sb.append(':');
            ArrayList arrayList = eh0Var2.b;
            sb.append(arrayList != null ? arrayList.size() : 0);
            sb.append("}, ");
            eh0Var2 = eh0Var2.c;
            z = true;
        }
        if (z) {
            sb.delete(sb.length() - 2, sb.length());
        }
        sb.append(" )");
        return sb.toString();
    }
}
