package defpackage;

import android.graphics.Canvas;
import android.graphics.Paint;
import androidx.core.graphics.ColorUtils;
import androidx.recyclerview.widget.RecyclerView;
import com.google.android.material.carousel.CarouselLayoutManager;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hk extends RecyclerView.ItemDecoration {
    public final Paint a;
    public final List b;

    public hk() {
        Paint paint = new Paint();
        this.a = paint;
        this.b = Collections.unmodifiableList(new ArrayList());
        paint.setStrokeWidth(5.0f);
        paint.setColor(-65281);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.ItemDecoration
    public final void onDrawOver(Canvas canvas, RecyclerView recyclerView, RecyclerView.State state) {
        Canvas canvas2;
        super.onDrawOver(canvas, recyclerView, state);
        float dimension = recyclerView.getResources().getDimension(ag1.m3_carousel_debug_keyline_width);
        Paint paint = this.a;
        paint.setStrokeWidth(dimension);
        Iterator it = this.b.iterator();
        while (it.hasNext()) {
            ((jq0) it.next()).getClass();
            paint.setColor(ColorUtils.blendARGB(-65281, -16776961, qf.HUE_RED));
            if (((CarouselLayoutManager) recyclerView.getLayoutManager()).d()) {
                canvas2 = canvas;
                canvas2.drawLine(qf.HUE_RED, ((CarouselLayoutManager) recyclerView.getLayoutManager()).b.e(), qf.HUE_RED, ((CarouselLayoutManager) recyclerView.getLayoutManager()).b.a(), paint);
            } else {
                canvas2 = canvas;
                canvas2.drawLine(((CarouselLayoutManager) recyclerView.getLayoutManager()).b.b(), qf.HUE_RED, ((CarouselLayoutManager) recyclerView.getLayoutManager()).b.c(), qf.HUE_RED, paint);
            }
            canvas = canvas2;
        }
    }
}
