package defpackage;

import android.content.Context;
import android.graphics.drawable.Drawable;
import android.view.KeyEvent;
import android.view.MotionEvent;
import android.widget.HeaderViewListAdapter;
import android.widget.ListAdapter;
import androidx.appcompat.view.menu.ListMenuItemView;
import androidx.appcompat.view.menu.MenuBuilder;
import androidx.appcompat.view.menu.MenuItemImpl;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d01 extends l10 {
    public final byte m;
    public final byte n;
    public tz0 o;
    public MenuItemImpl p;

    public d01(Context context, boolean z) {
        super(context, z);
        if (1 == context.getResources().getConfiguration().getLayoutDirection()) {
            this.m = (byte) 21;
            this.n = (byte) 22;
        } else {
            this.m = (byte) 22;
            this.n = (byte) 21;
        }
    }

    @Override // defpackage.l10, android.view.View
    public final boolean onHoverEvent(MotionEvent motionEvent) {
        nz0 nz0Var;
        int headersCount;
        int iPointToPosition;
        int i;
        if (this.o != null) {
            ListAdapter adapter = getAdapter();
            if (adapter instanceof HeaderViewListAdapter) {
                HeaderViewListAdapter headerViewListAdapter = (HeaderViewListAdapter) adapter;
                headersCount = headerViewListAdapter.getHeadersCount();
                nz0Var = (nz0) headerViewListAdapter.getWrappedAdapter();
            } else {
                nz0Var = (nz0) adapter;
                headersCount = 0;
            }
            MenuItemImpl menuItemImplB = (motionEvent.getAction() == 10 || (iPointToPosition = pointToPosition((int) motionEvent.getX(), (int) motionEvent.getY())) == -1 || (i = iPointToPosition - headersCount) < 0 || i >= nz0Var.getCount()) ? null : nz0Var.getItem(i);
            MenuItemImpl menuItemImpl = this.p;
            if (menuItemImpl != menuItemImplB) {
                MenuBuilder menuBuilder = nz0Var.a;
                if (menuItemImpl != null) {
                    this.o.i(menuBuilder, menuItemImpl);
                }
                this.p = menuItemImplB;
                if (menuItemImplB != null) {
                    this.o.e(menuBuilder, menuItemImplB);
                }
            }
        }
        return super.onHoverEvent(motionEvent);
    }

    @Override // android.widget.ListView, android.widget.AbsListView, android.view.View, android.view.KeyEvent.Callback
    public final boolean onKeyDown(int i, KeyEvent keyEvent) {
        ListMenuItemView listMenuItemView = (ListMenuItemView) getSelectedView();
        if (listMenuItemView != null && i == this.m) {
            if (listMenuItemView.isEnabled() && listMenuItemView.getItemData().hasSubMenu()) {
                performItemClick(listMenuItemView, getSelectedItemPosition(), getSelectedItemId());
            }
            return true;
        }
        if (listMenuItemView == null || i != this.n) {
            return super.onKeyDown(i, keyEvent);
        }
        setSelection(-1);
        ListAdapter adapter = getAdapter();
        (adapter instanceof HeaderViewListAdapter ? (nz0) ((HeaderViewListAdapter) adapter).getWrappedAdapter() : (nz0) adapter).a.close(false);
        return true;
    }

    public void setHoverListener(tz0 tz0Var) {
        this.o = tz0Var;
    }

    @Override // defpackage.l10, android.widget.AbsListView
    public /* bridge */ /* synthetic */ void setSelector(Drawable drawable) {
        super.setSelector(drawable);
    }
}
