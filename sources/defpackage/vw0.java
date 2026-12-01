package defpackage;

import android.graphics.Canvas;
import android.graphics.Paint;
import android.view.View;
import androidx.core.util.Pair;
import androidx.recyclerview.widget.GridLayoutManager;
import androidx.recyclerview.widget.RecyclerView;
import java.util.Calendar;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vw0 extends RecyclerView.ItemDecoration {
    public final Calendar a = u92.i(null);
    public final Calendar b = u92.i(null);
    public final /* synthetic */ zw0 c;

    public vw0(zw0 zw0Var) {
        this.c = zw0Var;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.ItemDecoration
    public final void onDraw(Canvas canvas, RecyclerView recyclerView, RecyclerView.State state) {
        if ((recyclerView.getAdapter() instanceof xi2) && (recyclerView.getLayoutManager() instanceof GridLayoutManager)) {
            xi2 xi2Var = (xi2) recyclerView.getAdapter();
            GridLayoutManager gridLayoutManager = (GridLayoutManager) recyclerView.getLayoutManager();
            zw0 zw0Var = this.c;
            for (Pair<Long, Long> pair : zw0Var.b.getSelectedRanges()) {
                Long l = pair.first;
                if (l != null && pair.second != null) {
                    long jLongValue = l.longValue();
                    Calendar calendar = this.a;
                    calendar.setTimeInMillis(jLongValue);
                    long jLongValue2 = pair.second.longValue();
                    Calendar calendar2 = this.b;
                    calendar2.setTimeInMillis(jLongValue2);
                    int i = calendar.get(1) - xi2Var.a.c.a.c;
                    int i2 = calendar2.get(1) - xi2Var.a.c.a.c;
                    View viewFindViewByPosition = gridLayoutManager.findViewByPosition(i);
                    View viewFindViewByPosition2 = gridLayoutManager.findViewByPosition(i2);
                    int spanCount = i / gridLayoutManager.getSpanCount();
                    int spanCount2 = i2 / gridLayoutManager.getSpanCount();
                    for (int i3 = spanCount; i3 <= spanCount2; i3++) {
                        View viewFindViewByPosition3 = gridLayoutManager.findViewByPosition(gridLayoutManager.getSpanCount() * i3);
                        if (viewFindViewByPosition3 != null) {
                            int top = viewFindViewByPosition3.getTop() + ((ri) zw0Var.g.d).a.top;
                            int bottom = viewFindViewByPosition3.getBottom() - ((ri) zw0Var.g.d).a.bottom;
                            canvas.drawRect((i3 != spanCount || viewFindViewByPosition == null) ? 0 : (viewFindViewByPosition.getWidth() / 2) + viewFindViewByPosition.getLeft(), top, (i3 != spanCount2 || viewFindViewByPosition2 == null) ? recyclerView.getWidth() : (viewFindViewByPosition2.getWidth() / 2) + viewFindViewByPosition2.getLeft(), bottom, (Paint) zw0Var.g.h);
                        }
                    }
                }
            }
        }
    }
}
