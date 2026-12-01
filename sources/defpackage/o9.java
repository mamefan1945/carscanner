package defpackage;

import android.content.DialogInterface;
import android.graphics.drawable.Drawable;
import android.util.Log;
import android.widget.ListAdapter;
import android.widget.ListView;
import androidx.appcompat.app.AlertDialog;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o9 implements u9, DialogInterface.OnClickListener {
    public AlertDialog a;
    public p9 b;
    public CharSequence c;
    public final /* synthetic */ v9 d;

    public o9(v9 v9Var) {
        this.d = v9Var;
    }

    @Override // defpackage.u9
    public final boolean a() {
        AlertDialog alertDialog = this.a;
        if (alertDialog != null) {
            return alertDialog.isShowing();
        }
        return false;
    }

    @Override // defpackage.u9
    public final int c() {
        return 0;
    }

    @Override // defpackage.u9
    public final void d(int i) {
        Log.e("AppCompatSpinner", "Cannot set horizontal offset for MODE_DIALOG, ignoring");
    }

    @Override // defpackage.u9
    public final void dismiss() {
        AlertDialog alertDialog = this.a;
        if (alertDialog != null) {
            alertDialog.dismiss();
            this.a = null;
        }
    }

    @Override // defpackage.u9
    public final CharSequence f() {
        return this.c;
    }

    @Override // defpackage.u9
    public final Drawable g() {
        return null;
    }

    @Override // defpackage.u9
    public final void j(CharSequence charSequence) {
        this.c = charSequence;
    }

    @Override // defpackage.u9
    public final void k(int i) {
        Log.e("AppCompatSpinner", "Cannot set vertical offset for MODE_DIALOG, ignoring");
    }

    @Override // defpackage.u9
    public final void l(int i) {
        Log.e("AppCompatSpinner", "Cannot set horizontal (original) offset for MODE_DIALOG, ignoring");
    }

    @Override // defpackage.u9
    public final void m(int i, int i2) {
        if (this.b == null) {
            return;
        }
        v9 v9Var = this.d;
        AlertDialog.Builder builder = new AlertDialog.Builder(v9Var.getPopupContext());
        CharSequence charSequence = this.c;
        if (charSequence != null) {
            builder.setTitle(charSequence);
        }
        AlertDialog alertDialogCreate = builder.setSingleChoiceItems(this.b, v9Var.getSelectedItemPosition(), this).create();
        this.a = alertDialogCreate;
        ListView listView = alertDialogCreate.getListView();
        listView.setTextDirection(i);
        listView.setTextAlignment(i2);
        this.a.show();
    }

    @Override // defpackage.u9
    public final int n() {
        return 0;
    }

    @Override // defpackage.u9
    public final void o(ListAdapter listAdapter) {
        this.b = (p9) listAdapter;
    }

    @Override // android.content.DialogInterface.OnClickListener
    public final void onClick(DialogInterface dialogInterface, int i) {
        v9 v9Var = this.d;
        v9Var.setSelection(i);
        if (v9Var.getOnItemClickListener() != null) {
            v9Var.performItemClick(null, i, this.b.getItemId(i));
        }
        dismiss();
    }

    @Override // defpackage.u9
    public final void setBackgroundDrawable(Drawable drawable) {
        Log.e("AppCompatSpinner", "Cannot set popup background for MODE_DIALOG, ignoring");
    }
}
