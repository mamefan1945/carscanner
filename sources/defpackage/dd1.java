package defpackage;

import com.google.crypto.tink.prf.PrfSet;
import java.util.HashMap;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dd1 extends PrfSet {
    public final HashMap a;
    public final int b;

    public dd1(HashMap map, int i) {
        this.a = map;
        this.b = i;
    }

    @Override // com.google.crypto.tink.prf.PrfSet
    public final Map getPrfs() {
        return this.a;
    }

    @Override // com.google.crypto.tink.prf.PrfSet
    public final int getPrimaryId() {
        return this.b;
    }
}
