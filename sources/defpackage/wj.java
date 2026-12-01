package defpackage;

import androidx.car.app.model.CarIcon;
import androidx.core.graphics.drawable.IconCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wj {
    public final int[] a;
    public static final wj UNCONSTRAINED = new wj(new int[]{1, 2, 4});
    public static final wj DEFAULT = new wj(new int[]{1, 2});

    public wj(int[] iArr) {
        this.a = iArr;
    }

    public final void a(IconCompat iconCompat) {
        int type = iconCompat.getType();
        for (int i : this.a) {
            if (type == i) {
                if (type != 4 || "content".equalsIgnoreCase(iconCompat.getUri().getScheme())) {
                    return;
                }
                v20.k(iconCompat, "Unsupported URI scheme for: ");
                return;
            }
        }
        jj1.h(b2.j(type, "Custom icon type is not allowed: "));
    }

    public final void b(CarIcon carIcon) {
        if (carIcon == null || carIcon.getType() != 1) {
            return;
        }
        IconCompat icon = carIcon.getIcon();
        if (icon != null) {
            a(icon);
        } else {
            my1.k("Custom icon does not have a backing IconCompat");
        }
    }
}
