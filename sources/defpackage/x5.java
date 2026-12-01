package defpackage;

import android.R;
import android.content.Context;
import android.database.Cursor;
import android.view.View;
import android.view.ViewGroup;
import android.widget.CheckedTextView;
import android.widget.CursorAdapter;
import androidx.appcompat.app.AlertController$RecycleListView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class x5 extends CursorAdapter {
    public final int a;
    public final int b;
    public final /* synthetic */ AlertController$RecycleListView c;
    public final /* synthetic */ e6 d;
    public final /* synthetic */ b6 e;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public x5(b6 b6Var, Context context, Cursor cursor, AlertController$RecycleListView alertController$RecycleListView, e6 e6Var) {
        super(context, cursor, false);
        this.e = b6Var;
        this.c = alertController$RecycleListView;
        this.d = e6Var;
        Cursor cursor2 = getCursor();
        this.a = cursor2.getColumnIndexOrThrow(b6Var.mLabelColumn);
        this.b = cursor2.getColumnIndexOrThrow(b6Var.mIsCheckedColumn);
    }

    @Override // android.widget.CursorAdapter
    public final void bindView(View view, Context context, Cursor cursor) {
        ((CheckedTextView) view.findViewById(R.id.text1)).setText(cursor.getString(this.a));
        this.c.setItemChecked(cursor.getPosition(), cursor.getInt(this.b) == 1);
    }

    @Override // android.widget.CursorAdapter
    public final View newView(Context context, Cursor cursor, ViewGroup viewGroup) {
        return this.e.mInflater.inflate(this.d.L, viewGroup, false);
    }
}
