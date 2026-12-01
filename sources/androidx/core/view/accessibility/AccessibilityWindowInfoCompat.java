package androidx.core.view.accessibility;

import android.graphics.Rect;
import android.graphics.Region;
import android.os.Build;
import android.view.accessibility.AccessibilityWindowInfo;
import androidx.core.os.LocaleListCompat;
import defpackage.d1;
import defpackage.e1;
import defpackage.f1;
import defpackage.x0;
import defpackage.y0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AccessibilityWindowInfoCompat {
    public static final int TYPE_ACCESSIBILITY_OVERLAY = 4;
    public static final int TYPE_APPLICATION = 1;
    public static final int TYPE_INPUT_METHOD = 2;
    public static final int TYPE_MAGNIFICATION_OVERLAY = 6;
    public static final int TYPE_SPLIT_SCREEN_DIVIDER = 5;
    public static final int TYPE_SYSTEM = 3;
    public final AccessibilityWindowInfo a;

    public AccessibilityWindowInfoCompat() {
        if (Build.VERSION.SDK_INT >= 30) {
            this.a = x0.j();
        } else {
            this.a = null;
        }
    }

    public static AccessibilityWindowInfoCompat a(AccessibilityWindowInfo accessibilityWindowInfo) {
        if (accessibilityWindowInfo != null) {
            return new AccessibilityWindowInfoCompat(accessibilityWindowInfo);
        }
        return null;
    }

    public static AccessibilityWindowInfoCompat obtain(AccessibilityWindowInfoCompat accessibilityWindowInfoCompat) {
        if (accessibilityWindowInfoCompat == null) {
            return null;
        }
        return a(AccessibilityWindowInfo.obtain(accessibilityWindowInfoCompat.a));
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null || !(obj instanceof AccessibilityWindowInfoCompat)) {
            return false;
        }
        AccessibilityWindowInfo accessibilityWindowInfo = ((AccessibilityWindowInfoCompat) obj).a;
        AccessibilityWindowInfo accessibilityWindowInfo2 = this.a;
        if (accessibilityWindowInfo2 == null) {
            return accessibilityWindowInfo == null;
        }
        return accessibilityWindowInfo2.equals(accessibilityWindowInfo);
    }

    public AccessibilityNodeInfoCompat getAnchor() {
        if (Build.VERSION.SDK_INT >= 24) {
            return AccessibilityNodeInfoCompat.e(d1.j(this.a));
        }
        return null;
    }

    public void getBoundsInScreen(Rect rect) {
        this.a.getBoundsInScreen(rect);
    }

    public AccessibilityWindowInfoCompat getChild(int i) {
        return a(this.a.getChild(i));
    }

    public int getChildCount() {
        return this.a.getChildCount();
    }

    public int getDisplayId() {
        if (Build.VERSION.SDK_INT >= 33) {
            return f1.b(this.a);
        }
        return 0;
    }

    public int getId() {
        return this.a.getId();
    }

    public int getLayer() {
        return this.a.getLayer();
    }

    public LocaleListCompat getLocales() {
        return Build.VERSION.SDK_INT >= 34 ? LocaleListCompat.wrap(y0.e(this.a)) : LocaleListCompat.getEmptyLocaleList();
    }

    public AccessibilityWindowInfoCompat getParent() {
        return a(this.a.getParent());
    }

    public void getRegionInScreen(Region region) {
        int i = Build.VERSION.SDK_INT;
        AccessibilityWindowInfo accessibilityWindowInfo = this.a;
        if (i >= 33) {
            f1.f(accessibilityWindowInfo, region);
            return;
        }
        Rect rect = new Rect();
        accessibilityWindowInfo.getBoundsInScreen(rect);
        region.set(rect);
    }

    public AccessibilityNodeInfoCompat getRoot(int i) {
        return Build.VERSION.SDK_INT >= 33 ? f1.g(i, this.a) : getRoot();
    }

    public CharSequence getTitle() {
        if (Build.VERSION.SDK_INT >= 24) {
            return d1.q(this.a);
        }
        return null;
    }

    public long getTransitionTimeMillis() {
        if (Build.VERSION.SDK_INT >= 34) {
            return y0.i(this.a);
        }
        return 0L;
    }

    public int getType() {
        return this.a.getType();
    }

    public final int hashCode() {
        AccessibilityWindowInfo accessibilityWindowInfo = this.a;
        if (accessibilityWindowInfo == null) {
            return 0;
        }
        return accessibilityWindowInfo.hashCode();
    }

    public boolean isAccessibilityFocused() {
        return this.a.isAccessibilityFocused();
    }

    public boolean isActive() {
        return this.a.isActive();
    }

    public boolean isFocused() {
        return this.a.isFocused();
    }

    public boolean isInPictureInPictureMode() {
        if (Build.VERSION.SDK_INT >= 26) {
            return e1.J(this.a);
        }
        return false;
    }

    public final String toString() {
        String str;
        StringBuilder sb = new StringBuilder("AccessibilityWindowInfo[id=");
        Rect rect = new Rect();
        getBoundsInScreen(rect);
        sb.append(getId());
        sb.append(", type=");
        int type = getType();
        if (type == 1) {
            str = "TYPE_APPLICATION";
        } else if (type == 2) {
            str = "TYPE_INPUT_METHOD";
        } else if (type != 3) {
            str = type != 4 ? "<UNKNOWN>" : "TYPE_ACCESSIBILITY_OVERLAY";
        } else {
            str = "TYPE_SYSTEM";
        }
        sb.append(str);
        sb.append(", layer=");
        sb.append(getLayer());
        sb.append(", bounds=");
        sb.append(rect);
        sb.append(", focused=");
        sb.append(isFocused());
        sb.append(", active=");
        sb.append(isActive());
        sb.append(", hasParent=");
        sb.append(getParent() != null);
        sb.append(", hasChildren=");
        sb.append(getChildCount() > 0);
        sb.append(", transitionTime=");
        sb.append(getTransitionTimeMillis());
        sb.append(", locales=");
        sb.append(getLocales());
        sb.append(']');
        return sb.toString();
    }

    public AccessibilityWindowInfo unwrap() {
        return this.a;
    }

    public static AccessibilityWindowInfoCompat obtain() {
        return a(AccessibilityWindowInfo.obtain());
    }

    @Deprecated
    public void recycle() {
    }

    public AccessibilityNodeInfoCompat getRoot() {
        return AccessibilityNodeInfoCompat.e(this.a.getRoot());
    }

    private AccessibilityWindowInfoCompat(AccessibilityWindowInfo accessibilityWindowInfo) {
        this.a = accessibilityWindowInfo;
    }
}
