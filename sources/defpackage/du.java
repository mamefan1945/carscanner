package defpackage;

import com.google.android.gms.maps.model.BitmapDescriptor;
import com.google.android.gms.maps.model.Cap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class du extends Cap {
    public final BitmapDescriptor bitmapDescriptor;
    public final float refWidth;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public du(BitmapDescriptor bitmapDescriptor, float f) {
        super(bitmapDescriptor, f);
        e03.h(bitmapDescriptor, "bitmapDescriptor must not be null");
        if (f <= qf.HUE_RED) {
            jj1.h("refWidth must be positive");
            throw null;
        }
        this.bitmapDescriptor = bitmapDescriptor;
        this.refWidth = f;
    }

    @Override // com.google.android.gms.maps.model.Cap
    public final String toString() {
        StringBuilder sbV = b2.v("[CustomCap: bitmapDescriptor=", String.valueOf(this.bitmapDescriptor), " refWidth=");
        sbV.append(this.refWidth);
        sbV.append("]");
        return sbV.toString();
    }
}
