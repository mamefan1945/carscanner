package defpackage;

import android.content.res.Resources;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class py0 {
    public static final int a;

    static {
        Resources system = Resources.getSystem();
        int dimensionPixelSize = system.getDisplayMetrics().widthPixels;
        try {
            dimensionPixelSize = system.getDimensionPixelSize(system.getIdentifier("config_mediaMetadataBitmapMaxSize", "dimen", "android"));
        } catch (Resources.NotFoundException unused) {
        }
        a = dimensionPixelSize;
    }
}
