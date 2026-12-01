package defpackage;

import com.google.android.gms.maps.model.Cap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wh extends Cap {
    public final /* synthetic */ byte d;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ wh(int i, byte b) {
        super(i);
        this.d = b;
    }

    @Override // com.google.android.gms.maps.model.Cap
    public final String toString() {
        switch (this.d) {
            case 0:
                return "[ButtCap]";
            case 1:
                return "[RoundCap]";
            default:
                return "[SquareCap]";
        }
    }
}
