package defpackage;

import com.google.android.gms.maps.model.PatternItem;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class uv extends PatternItem {
    public final float length;

    public uv(float f) {
        super(0, Float.valueOf(Math.max(f, qf.HUE_RED)));
        this.length = Math.max(f, qf.HUE_RED);
    }

    @Override // com.google.android.gms.maps.model.PatternItem
    public final String toString() {
        return "[Dash: length=" + this.length + "]";
    }
}
