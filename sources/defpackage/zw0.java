package defpackage;

import android.R;
import android.content.Context;
import android.content.res.Resources;
import android.os.Bundle;
import android.view.ContextThemeWrapper;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.GridView;
import android.widget.ListAdapter;
import androidx.core.view.ViewCompat;
import androidx.recyclerview.widget.GridLayoutManager;
import androidx.recyclerview.widget.PagerSnapHelper;
import androidx.recyclerview.widget.RecyclerView;
import com.google.android.material.button.MaterialButton;
import com.google.android.material.datepicker.CalendarConstraints;
import com.google.android.material.datepicker.DateSelector;
import com.google.android.material.datepicker.DayViewDecorator;
import com.google.android.material.datepicker.MaterialDatePicker;
import com.google.android.material.datepicker.g;
import com.google.android.material.datepicker.i;
import com.google.android.material.datepicker.l;
import com.google.android.material.datepicker.m;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zw0<S> extends m {
    public int a;
    public DateSelector b;
    public CalendarConstraints c;
    public DayViewDecorator d;
    public j11 e;
    public yw0 f;
    public si g;
    public RecyclerView h;
    public RecyclerView i;
    public View j;
    public View k;
    public View l;
    public View m;

    @Override // com.google.android.material.datepicker.m
    public final void e(lx0 lx0Var) {
        this.onSelectionChangedListeners.add(lx0Var);
    }

    public final void f(j11 j11Var) {
        l lVar = (l) this.i.getAdapter();
        int i = lVar.a.a.i(j11Var);
        int i2 = i - lVar.a.a.i(this.e);
        boolean z = Math.abs(i2) > 3;
        boolean z2 = i2 > 0;
        this.e = j11Var;
        byte b = 2;
        if (z && z2) {
            this.i.scrollToPosition(i - 3);
            this.i.post(new af(this, i, b));
            return;
        }
        RecyclerView recyclerView = this.i;
        if (!z) {
            recyclerView.post(new af(this, i, b));
        } else {
            recyclerView.scrollToPosition(i + 3);
            this.i.post(new af(this, i, b));
        }
    }

    public final void g(yw0 yw0Var) {
        this.f = yw0Var;
        if (yw0Var == yw0.YEAR) {
            this.h.getLayoutManager().scrollToPosition(this.e.c - ((xi2) this.h.getAdapter()).a.c.a.c);
            this.l.setVisibility(0);
            this.m.setVisibility(8);
            this.j.setVisibility(8);
            this.k.setVisibility(8);
            return;
        }
        if (yw0Var == yw0.DAY) {
            this.l.setVisibility(8);
            this.m.setVisibility(0);
            this.j.setVisibility(0);
            this.k.setVisibility(0);
            f(this.e);
        }
    }

    @Override // androidx.fragment.app.Fragment
    public final void onCreate(Bundle bundle) {
        super.onCreate(bundle);
        if (bundle == null) {
            bundle = getArguments();
        }
        this.a = bundle.getInt("THEME_RES_ID_KEY");
        this.b = (DateSelector) bundle.getParcelable("GRID_SELECTOR_KEY");
        this.c = (CalendarConstraints) bundle.getParcelable("CALENDAR_CONSTRAINTS_KEY");
        this.d = (DayViewDecorator) bundle.getParcelable("DAY_VIEW_DECORATOR_KEY");
        this.e = (j11) bundle.getParcelable("CURRENT_MONTH_KEY");
    }

    @Override // androidx.fragment.app.Fragment
    public final View onCreateView(LayoutInflater layoutInflater, ViewGroup viewGroup, Bundle bundle) {
        int i;
        int i2;
        ContextThemeWrapper contextThemeWrapper = new ContextThemeWrapper(getContext(), this.a);
        this.g = new si(contextThemeWrapper);
        LayoutInflater layoutInflaterCloneInContext = layoutInflater.cloneInContext(contextThemeWrapper);
        j11 j11Var = this.c.a;
        byte b = 0;
        byte b2 = 1;
        if (MaterialDatePicker.h(contextThemeWrapper, R.attr.windowFullscreen)) {
            i = hh1.mtrl_calendar_vertical;
            i2 = 1;
        } else {
            i = hh1.mtrl_calendar_horizontal;
            i2 = 0;
        }
        View viewInflate = layoutInflaterCloneInContext.inflate(i, viewGroup, false);
        Resources resources = requireContext().getResources();
        int dimensionPixelOffset = resources.getDimensionPixelOffset(ag1.mtrl_calendar_navigation_bottom_padding) + resources.getDimensionPixelOffset(ag1.mtrl_calendar_navigation_top_padding) + resources.getDimensionPixelSize(ag1.mtrl_calendar_navigation_height);
        int dimensionPixelSize = resources.getDimensionPixelSize(ag1.mtrl_calendar_days_of_week_height);
        int i3 = i.g;
        viewInflate.setMinimumHeight(dimensionPixelOffset + dimensionPixelSize + (resources.getDimensionPixelOffset(ag1.mtrl_calendar_month_vertical_padding) * (i3 - 1)) + (resources.getDimensionPixelSize(ag1.mtrl_calendar_day_height) * i3) + resources.getDimensionPixelOffset(ag1.mtrl_calendar_bottom_padding));
        GridView gridView = (GridView) viewInflate.findViewById(pg1.mtrl_calendar_days_of_week);
        ViewCompat.setAccessibilityDelegate(gridView, new tw0(b));
        int i4 = this.c.e;
        gridView.setAdapter((ListAdapter) (i4 > 0 ? new ew(i4) : new ew()));
        gridView.setNumColumns(j11Var.d);
        gridView.setEnabled(false);
        this.i = (RecyclerView) viewInflate.findViewById(pg1.mtrl_calendar_months);
        this.i.setLayoutManager(new uw0(this, getContext(), i2, i2));
        this.i.setTag("MONTHS_VIEW_GROUP_TAG");
        l lVar = new l(contextThemeWrapper, this.b, this.c, this.d, new g(this));
        this.i.setAdapter(lVar);
        int integer = contextThemeWrapper.getResources().getInteger(ch1.mtrl_calendar_year_selector_span);
        int i5 = pg1.mtrl_calendar_year_selector_frame;
        RecyclerView recyclerView = (RecyclerView) viewInflate.findViewById(i5);
        this.h = recyclerView;
        if (recyclerView != null) {
            recyclerView.setHasFixedSize(true);
            this.h.setLayoutManager(new GridLayoutManager((Context) contextThemeWrapper, integer, 1, false));
            this.h.setAdapter(new xi2(this));
            this.h.addItemDecoration(new vw0(this));
        }
        int i6 = pg1.month_navigation_fragment_toggle;
        if (viewInflate.findViewById(i6) != null) {
            MaterialButton materialButton = (MaterialButton) viewInflate.findViewById(i6);
            materialButton.setTag("SELECTOR_TOGGLE_TAG");
            ViewCompat.setAccessibilityDelegate(materialButton, new sg(this, (byte) 2));
            View viewFindViewById = viewInflate.findViewById(pg1.month_navigation_previous);
            this.j = viewFindViewById;
            viewFindViewById.setTag("NAVIGATION_PREV_TAG");
            View viewFindViewById2 = viewInflate.findViewById(pg1.month_navigation_next);
            this.k = viewFindViewById2;
            viewFindViewById2.setTag("NAVIGATION_NEXT_TAG");
            this.l = viewInflate.findViewById(i5);
            this.m = viewInflate.findViewById(pg1.mtrl_calendar_day_selector_frame);
            g(yw0.DAY);
            materialButton.setText(this.e.h());
            this.i.addOnScrollListener(new ww0(this, lVar, materialButton));
            materialButton.setOnClickListener(new i1(this, (byte) 4));
            this.k.setOnClickListener(new xw0(this, lVar));
            this.j.setOnClickListener(new sw0(this, lVar));
        }
        if (!MaterialDatePicker.h(contextThemeWrapper, R.attr.windowFullscreen)) {
            new PagerSnapHelper().attachToRecyclerView(this.i);
        }
        this.i.scrollToPosition(lVar.a.a.i(this.e));
        ViewCompat.setAccessibilityDelegate(this.i, new tw0(b2));
        return viewInflate;
    }

    @Override // androidx.fragment.app.Fragment
    public final void onSaveInstanceState(Bundle bundle) {
        super.onSaveInstanceState(bundle);
        bundle.putInt("THEME_RES_ID_KEY", this.a);
        bundle.putParcelable("GRID_SELECTOR_KEY", this.b);
        bundle.putParcelable("CALENDAR_CONSTRAINTS_KEY", this.c);
        bundle.putParcelable("DAY_VIEW_DECORATOR_KEY", this.d);
        bundle.putParcelable("CURRENT_MONTH_KEY", this.e);
    }
}
