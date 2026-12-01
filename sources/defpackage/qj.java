package defpackage;

import androidx.car.app.model.CarColor;
import java.util.HashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qj {
    public final HashSet a = new HashSet();
    public static final qj UNCONSTRAINED = new qj(new int[]{0, 1, 2, 3, 4, 5, 6, 7});
    public static final qj STANDARD_ONLY = new qj(new int[]{1, 2, 3, 4, 5, 6, 7});

    public qj(int[] iArr) {
        for (int i : iArr) {
            this.a.add(Integer.valueOf(i));
        }
    }

    public final void a(CarColor carColor) {
        if (this.a.contains(Integer.valueOf(carColor.getType()))) {
            return;
        }
        v20.k(carColor, "Car color type is not allowed: ");
    }
}
