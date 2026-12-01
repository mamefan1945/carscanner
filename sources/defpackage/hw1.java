package defpackage;

import com.google.crypto.tink.shaded.protobuf.f3;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hw1 extends db {
    public final /* synthetic */ f3 c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public hw1(f3 f3Var) {
        super(f3Var, (byte) 1);
        this.c = f3Var;
    }

    @Override // defpackage.db, java.util.AbstractCollection, java.util.Collection, java.lang.Iterable, java.util.Set
    public final Iterator iterator() {
        return new gw1(this.c);
    }
}
