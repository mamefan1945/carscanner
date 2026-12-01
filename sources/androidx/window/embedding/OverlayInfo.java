package androidx.window.embedding;

import android.app.Activity;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class OverlayInfo {
    public final String a;
    public final OverlayAttributes b;
    public final ActivityStack c;

    public OverlayInfo(String str, OverlayAttributes overlayAttributes, ActivityStack activityStack) {
        this.a = str;
        this.b = overlayAttributes;
        this.c = activityStack;
    }

    public final boolean contains(Activity activity) {
        activity.getClass();
        ActivityStack activityStack = this.c;
        if (activityStack != null) {
            return activityStack.contains(activity);
        }
        return false;
    }

    public final ActivityStack getActivityStack() {
        return this.c;
    }

    public final OverlayAttributes getCurrentOverlayAttributes() {
        return this.b;
    }

    public final String getOverlayTag() {
        return this.a;
    }

    public final String toString() {
        return "OverlayInfo: {tag=" + this.a + ", currentOverlayAttrs=" + this.b + ", activityStack=" + this.c + '}';
    }
}
