package defpackage;

import androidx.car.app.model.CarIconSpan;
import androidx.car.app.model.CarText;
import androidx.car.app.model.ClickableSpan;
import androidx.car.app.model.DistanceSpan;
import androidx.car.app.model.DurationSpan;
import androidx.car.app.model.ForegroundCarColorSpan;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zj {
    public final HashSet a;
    public static final zj CONSERVATIVE = new zj(Collections.EMPTY_LIST);
    public static final zj UNCONSTRAINED = new zj(Arrays.asList(CarIconSpan.class, ClickableSpan.class, DistanceSpan.class, DurationSpan.class, ForegroundCarColorSpan.class));
    public static final zj CLICKABLE_TEXT_ONLY = new zj(Arrays.asList(ClickableSpan.class, DistanceSpan.class, DurationSpan.class));
    public static final zj COLOR_ONLY = new zj(Arrays.asList(ForegroundCarColorSpan.class));
    public static final zj TEXT_ONLY = new zj(Arrays.asList(DistanceSpan.class, DurationSpan.class));
    public static final zj TEXT_AND_ICON = new zj(Arrays.asList(DistanceSpan.class, DurationSpan.class, CarIconSpan.class));
    public static final zj TEXT_WITH_COLORS = new zj(Arrays.asList(DistanceSpan.class, DurationSpan.class, ForegroundCarColorSpan.class));
    public static final zj TEXT_WITH_COLORS_AND_ICON = new zj(Arrays.asList(DistanceSpan.class, DurationSpan.class, ForegroundCarColorSpan.class, CarIconSpan.class));

    public zj(List list) {
        this.a = new HashSet(list);
    }

    public final void a(List list) {
        Iterator it = list.iterator();
        while (it.hasNext()) {
            Class<?> cls = ((CarText.SpanWrapper) it.next()).getCarSpan().getClass();
            if (!this.a.contains(cls)) {
                jj1.h("CarSpan type is not allowed: ".concat(cls.getSimpleName()));
                return;
            }
        }
    }

    public final void b(CarText carText) {
        a(carText.getSpans());
        Iterator<List<CarText.SpanWrapper>> it = carText.getSpansForVariants().iterator();
        while (it.hasNext()) {
            a(it.next());
        }
    }
}
