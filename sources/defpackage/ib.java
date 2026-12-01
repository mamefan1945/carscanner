package defpackage;

import java.util.Collection;
import java.util.Iterator;
import java.util.Map;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ib extends qv1 implements Map {
    public db d;
    public fb e;
    public hb f;

    @Override // java.util.Map
    public final Set entrySet() {
        db dbVar = this.d;
        if (dbVar != null) {
            return dbVar;
        }
        db dbVar2 = new db(this, (byte) 0);
        this.d = dbVar2;
        return dbVar2;
    }

    public final boolean i(Collection collection) {
        Iterator it = collection.iterator();
        while (it.hasNext()) {
            if (!super.containsKey(it.next())) {
                return false;
            }
        }
        return true;
    }

    public final boolean j(Collection collection) {
        int i = this.c;
        Iterator it = collection.iterator();
        while (it.hasNext()) {
            super.remove(it.next());
        }
        return i != this.c;
    }

    public final boolean k(Collection collection) {
        int i = this.c;
        for (int i2 = i - 1; i2 >= 0; i2--) {
            if (!collection.contains(f(i2))) {
                g(i2);
            }
        }
        return i != this.c;
    }

    @Override // java.util.Map
    public final Set keySet() {
        fb fbVar = this.e;
        if (fbVar != null) {
            return fbVar;
        }
        fb fbVar2 = new fb(this);
        this.e = fbVar2;
        return fbVar2;
    }

    @Override // java.util.Map
    public void putAll(Map<Object, Object> map) {
        b(map.size() + this.c);
        for (Map.Entry<Object, Object> entry : map.entrySet()) {
            put(entry.getKey(), entry.getValue());
        }
    }

    @Override // java.util.Map
    public final Collection values() {
        hb hbVar = this.f;
        if (hbVar != null) {
            return hbVar;
        }
        hb hbVar2 = new hb(this);
        this.f = hbVar2;
        return hbVar2;
    }
}
