package defpackage;

import android.os.Build;
import android.text.TextUtils;
import android.view.View;
import androidx.core.view.AccessibilityDelegateCompat;
import androidx.core.view.ViewCompat;
import androidx.core.view.c;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fb2 {
    public final int a;
    public final Class b;
    public final byte c;
    public final byte d;
    public final /* synthetic */ byte e;

    /* JADX WARN: Multi-variable type inference failed */
    public fb2(int i, Class cls, int i2, int i3, byte b) {
        this.e = b;
        this.a = i;
        this.b = cls;
        this.d = i2;
        this.c = i3;
    }

    /* JADX WARN: Code duplicated, block: B:35:0x0080  */
    /* JADX WARN: Code duplicated, block: B:54:0x00b9  */
    /* JADX WARN: Code duplicated, block: B:56:0x00bf  */
    /* JADX WARN: Code duplicated, block: B:62:? A[ADDED_TO_REGION, REMOVE, RETURN, SYNTHETIC] */
    public final void a(View view, Object obj) {
        Object tag;
        boolean zEquals;
        boolean z;
        AccessibilityDelegateCompat accessibilityDelegate;
        int i = Build.VERSION.SDK_INT;
        byte b = this.e;
        byte b2 = this.c;
        if (i >= b2) {
            switch (b) {
                case 0:
                    c.j(view, ((Boolean) obj).booleanValue());
                    break;
                case 1:
                    c.h(view, (CharSequence) obj);
                    break;
                case 2:
                    qb2.g(view, (CharSequence) obj);
                    break;
                default:
                    c.g(view, ((Boolean) obj).booleanValue());
                    break;
            }
            return;
        }
        int i2 = Build.VERSION.SDK_INT;
        int i3 = this.a;
        if (i2 >= b2) {
            switch (b) {
                case 0:
                    tag = Boolean.valueOf(c.d(view));
                    break;
                case 1:
                    tag = c.b(view);
                    break;
                case 2:
                    tag = qb2.c(view);
                    break;
                default:
                    tag = Boolean.valueOf(c.c(view));
                    break;
            }
        } else {
            tag = view.getTag(i3);
            if (!this.b.isInstance(tag)) {
                tag = null;
            }
        }
        boolean z2 = false;
        switch (b) {
            case 0:
                Boolean bool = (Boolean) tag;
                Boolean bool2 = (Boolean) obj;
                if ((bool != null && bool.booleanValue()) == (bool2 != null && bool2.booleanValue())) {
                    z2 = true;
                }
                z = !z2;
                if (z) {
                    accessibilityDelegate = ViewCompat.getAccessibilityDelegate(view);
                    if (accessibilityDelegate == null) {
                        accessibilityDelegate = new AccessibilityDelegateCompat();
                    }
                    ViewCompat.setAccessibilityDelegate(view, accessibilityDelegate);
                    view.setTag(i3, obj);
                    ViewCompat.g(this.d, view);
                }
            case 1:
                zEquals = TextUtils.equals((CharSequence) tag, (CharSequence) obj);
                break;
            case 2:
                zEquals = TextUtils.equals((CharSequence) tag, (CharSequence) obj);
                break;
            default:
                Boolean bool3 = (Boolean) tag;
                Boolean bool4 = (Boolean) obj;
                if ((bool3 != null && bool3.booleanValue()) == (bool4 != null && bool4.booleanValue())) {
                    z2 = true;
                }
                z = !z2;
                if (z) {
                    accessibilityDelegate = ViewCompat.getAccessibilityDelegate(view);
                    if (accessibilityDelegate == null) {
                        accessibilityDelegate = new AccessibilityDelegateCompat();
                    }
                    ViewCompat.setAccessibilityDelegate(view, accessibilityDelegate);
                    view.setTag(i3, obj);
                    ViewCompat.g(this.d, view);
                }
        }
        z = !zEquals;
        if (z) {
            accessibilityDelegate = ViewCompat.getAccessibilityDelegate(view);
            if (accessibilityDelegate == null) {
                accessibilityDelegate = new AccessibilityDelegateCompat();
            }
            ViewCompat.setAccessibilityDelegate(view, accessibilityDelegate);
            view.setTag(i3, obj);
            ViewCompat.g(this.d, view);
        }
    }
}
