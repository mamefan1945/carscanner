package defpackage;

import com.google.common.collect.ImmutableList;
import java.util.AbstractMap;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lk1 extends ImmutableList {
    public final /* synthetic */ mk1 c;

    public lk1(mk1 mk1Var) {
        this.c = mk1Var;
    }

    @Override // java.util.List
    public final Object get(int i) {
        mk1 mk1Var = this.c;
        y23.e(i, mk1Var.e);
        Object[] objArr = mk1Var.d;
        int i2 = i * 2;
        Object obj = objArr[i2];
        Objects.requireNonNull(obj);
        Object obj2 = objArr[i2 + 1];
        Objects.requireNonNull(obj2);
        return new AbstractMap.SimpleImmutableEntry(obj, obj2);
    }

    @Override // com.google.common.collect.ImmutableCollection
    public final boolean h() {
        return true;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final int size() {
        return this.c.e;
    }
}
