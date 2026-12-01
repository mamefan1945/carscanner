package androidx.emoji2.viewsintegration;

import android.text.method.KeyListener;
import android.text.method.NumberKeyListener;
import android.view.inputmethod.EditorInfo;
import android.view.inputmethod.InputConnection;
import android.widget.EditText;
import androidx.emoji2.text.EmojiCompat;
import defpackage.e40;
import defpackage.f40;
import defpackage.i40;
import defpackage.nc1;
import defpackage.q40;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EmojiEditTextHelper {
    public int a;
    public int b;
    public final EditText c;
    public final q40 d;

    public EmojiEditTextHelper(EditText editText, boolean z) {
        this.a = Integer.MAX_VALUE;
        this.b = 0;
        nc1.f(editText, "editText cannot be null");
        this.c = editText;
        q40 q40Var = new q40(editText, z);
        this.d = q40Var;
        editText.addTextChangedListener(q40Var);
        if (e40.b == null) {
            synchronized (e40.a) {
                try {
                    if (e40.b == null) {
                        e40 e40Var = new e40();
                        try {
                            e40.c = Class.forName("android.text.DynamicLayout$ChangeWatcher", false, e40.class.getClassLoader());
                        } catch (Throwable unused) {
                        }
                        e40.b = e40Var;
                    }
                } catch (Throwable th) {
                    throw th;
                }
            }
        }
        editText.setEditableFactory(e40.b);
    }

    public int getEmojiReplaceStrategy() {
        return this.b;
    }

    public KeyListener getKeyListener(KeyListener keyListener) {
        if (keyListener instanceof i40) {
            return keyListener;
        }
        if (keyListener == null) {
            return null;
        }
        return keyListener instanceof NumberKeyListener ? keyListener : new i40(keyListener);
    }

    public int getMaxEmojiCount() {
        return this.a;
    }

    public boolean isEnabled() {
        return this.d.f;
    }

    public InputConnection onCreateInputConnection(InputConnection inputConnection, EditorInfo editorInfo) {
        if (inputConnection == null) {
            return null;
        }
        return inputConnection instanceof f40 ? inputConnection : new f40(editorInfo, inputConnection, this.c);
    }

    public void setEmojiReplaceStrategy(int i) {
        this.b = i;
        this.d.e = i;
    }

    public void setEnabled(boolean z) {
        q40 q40Var = this.d;
        if (q40Var.f != z) {
            if (q40Var.c != null) {
                EmojiCompat.get().unregisterInitCallback(q40Var.c);
            }
            q40Var.f = z;
            if (z) {
                q40.a(q40Var.a, EmojiCompat.get().getLoadState());
            }
        }
    }

    public void setMaxEmojiCount(int i) {
        nc1.e(i, "maxEmojiCount should be greater than 0");
        this.a = i;
        this.d.d = i;
    }

    public EmojiEditTextHelper(EditText editText) {
        this(editText, true);
    }
}
