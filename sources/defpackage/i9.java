package defpackage;

import android.app.Activity;
import android.content.ClipData;
import android.os.Build;
import android.text.Selection;
import android.text.Spannable;
import android.view.DragEvent;
import android.view.View;
import android.widget.TextView;
import androidx.core.view.ViewCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class i9 {
    public static boolean a(DragEvent dragEvent, TextView textView, Activity activity) {
        ks gv0Var;
        activity.requestDragAndDropPermissions(dragEvent);
        int offsetForPosition = textView.getOffsetForPosition(dragEvent.getX(), dragEvent.getY());
        textView.beginBatchEdit();
        try {
            Selection.setSelection((Spannable) textView.getText(), offsetForPosition);
            ClipData clipData = dragEvent.getClipData();
            if (Build.VERSION.SDK_INT >= 31) {
                gv0Var = new gv0(clipData, 3);
            } else {
                ls lsVar = new ls();
                lsVar.b = clipData;
                lsVar.c = 3;
                gv0Var = lsVar;
            }
            ViewCompat.performReceiveContent(textView, gv0Var.build());
            return true;
        } finally {
            textView.endBatchEdit();
        }
    }

    public static boolean b(DragEvent dragEvent, View view, Activity activity) {
        ks gv0Var;
        activity.requestDragAndDropPermissions(dragEvent);
        ClipData clipData = dragEvent.getClipData();
        if (Build.VERSION.SDK_INT >= 31) {
            gv0Var = new gv0(clipData, 3);
        } else {
            ls lsVar = new ls();
            lsVar.b = clipData;
            lsVar.c = 3;
            gv0Var = lsVar;
        }
        ViewCompat.performReceiveContent(view, gv0Var.build());
        return true;
    }
}
