package defpackage;

import android.content.Context;
import android.content.Intent;
import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import android.os.ParcelFileDescriptor;
import android.os.Parcelable;
import androidx.core.app.NotificationCompat;
import com.google.android.play.core.tasks.Task;
import com.google.android.play.core.tasks.Tasks;
import com.google.android.play.core.tasks.zzi;
import java.io.File;
import java.io.FileNotFoundException;
import java.io.FilenameFilter;
import java.io.IOException;
import java.security.NoSuchAlgorithmException;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.List;
import java.util.concurrent.Executor;
import java.util.concurrent.atomic.AtomicInteger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r53 implements zm3 {
    public static final zm2 f = new zm2("FakeAssetPackService");
    public final String a;
    public final hs2 b;
    public final y73 c;
    public final q23 d;
    public final Handler e = new Handler(Looper.getMainLooper());

    static {
        new AtomicInteger(1);
    }

    public r53(File file, hs2 hs2Var, Context context, y73 y73Var, q23 q23Var) {
        this.a = file.getAbsolutePath();
        this.b = hs2Var;
        this.c = y73Var;
        this.d = q23Var;
    }

    @Override // defpackage.zm3
    public final Task a(HashMap map) {
        f.d("syncPacks()", new Object[0]);
        return Tasks.zzb(new ArrayList());
    }

    @Override // defpackage.zm3
    public final void b(final int i, final String str) {
        f.d("notifyModuleCompleted", new Object[0]);
        ((Executor) this.d.mo70a()).execute(new Runnable() { // from class: l53
            @Override // java.lang.Runnable
            public final void run() {
                r53 r53Var = this.zza;
                int i2 = i;
                String str2 = str;
                r53Var.getClass();
                try {
                    r53Var.h(i2, str2);
                } catch (pt0 e) {
                    r53.f.e("notifyModuleCompleted failed", e);
                }
            }
        });
    }

    /* JADX WARN: Type inference fix 'apply assigned field type' failed
    java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$ArrayArg
    	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
    	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
    	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
     */
    @Override // defpackage.zm3
    public final Task c(int i, String str, String str2, int i2) {
        Object[] objArr = {Integer.valueOf(i), str, str2, Integer.valueOf(i2)};
        zm2 zm2Var = f;
        zm2Var.d("getChunkFileDescriptor(session=%d, %s, %s, %d)", objArr);
        zzi zziVar = new zzi();
        try {
            for (File file : i(str)) {
                if (px2.w(file).equals(str2)) {
                    zziVar.zzc(ParcelFileDescriptor.open(file, 268435456));
                    return zziVar.zza();
                }
            }
            throw new pt0("Local testing slice for '" + str2 + "' not found.");
        } catch (FileNotFoundException e) {
            zm2Var.e("getChunkFileDescriptor failed", e);
            zziVar.zzb(new pt0("Asset Slice file not found.", e));
        } catch (pt0 e2) {
            zm2Var.e("getChunkFileDescriptor failed", e2);
            zziVar.zzb(e2);
        }
    }

    @Override // defpackage.zm3
    public final void d() {
        f.d("keepAlive", new Object[0]);
    }

    @Override // defpackage.zm3
    public final void e(int i, String str, String str2, int i2) {
        f.d("notifyChunkTransferred", new Object[0]);
    }

    @Override // defpackage.zm3
    public final void f(int i) {
        f.d("notifySessionFailed", new Object[0]);
    }

    @Override // defpackage.zm3
    public final void g(List list) {
        f.d("cancelDownload(%s)", list);
    }

    public final void h(int i, String str) throws pt0 {
        Bundle bundle = new Bundle();
        y73 y73Var = this.c;
        bundle.putInt("app_version_code", y73Var.a());
        bundle.putInt("session_id", i);
        File[] fileArrI = i(str);
        ArrayList<String> arrayList = new ArrayList<>();
        long length = 0;
        for (File file : fileArrI) {
            length += file.length();
            ArrayList<? extends Parcelable> arrayList2 = new ArrayList<>();
            arrayList2.add(null);
            String strW = px2.w(file);
            bundle.putParcelableArrayList(e03.L("chunk_intents", str, strW), arrayList2);
            try {
                bundle.putString(e03.L("uncompressed_hash_sha256", str, strW), d72.B(Arrays.asList(file)));
                bundle.putLong(e03.L("uncompressed_size", str, strW), file.length());
                arrayList.add(strW);
            } catch (IOException e) {
                throw new pt0(String.format("Could not digest file: %s.", file), e);
            } catch (NoSuchAlgorithmException e2) {
                throw new pt0("SHA256 algorithm not supported.", e2);
            }
        }
        bundle.putStringArrayList(e03.I("slice_ids", str), arrayList);
        bundle.putLong(e03.I("pack_version", str), y73Var.a());
        bundle.putInt(e03.I(NotificationCompat.CATEGORY_STATUS, str), 4);
        bundle.putInt(e03.I("error_code", str), 0);
        bundle.putLong(e03.I("bytes_downloaded", str), length);
        bundle.putLong(e03.I("total_bytes_to_download", str), length);
        bundle.putStringArrayList("pack_names", new ArrayList<>(Arrays.asList(str)));
        bundle.putLong("bytes_downloaded", length);
        bundle.putLong("total_bytes_to_download", length);
        final Intent intentPutExtra = new Intent("com.google.android.play.core.assetpacks.receiver.ACTION_SESSION_UPDATE").putExtra("com.google.android.play.core.assetpacks.receiver.EXTRA_SESSION_STATE", bundle);
        this.e.post(new Runnable() { // from class: n53
            @Override // java.lang.Runnable
            public final void run() {
                r53 r53Var = this.zza;
                r53Var.b.a(intentPutExtra);
            }
        });
    }

    public final File[] i(final String str) throws pt0 {
        File file = new File(this.a);
        if (!file.isDirectory()) {
            throw new pt0(String.format("Local testing directory '%s' not found.", file));
        }
        File[] fileArrListFiles = file.listFiles(new FilenameFilter() { // from class: k53
            @Override // java.io.FilenameFilter
            public final boolean accept(File file2, String str2) {
                return str2.startsWith(String.valueOf(str).concat("-")) && str2.endsWith(".apk");
            }
        });
        if (fileArrListFiles == null) {
            throw new pt0(b2.q("Failed fetching APKs for pack '", str, "'."));
        }
        if (fileArrListFiles.length == 0) {
            throw new pt0(b2.q("No APKs available for pack '", str, "'."));
        }
        for (File file2 : fileArrListFiles) {
            if (px2.w(file2).equals(str)) {
                return fileArrListFiles;
            }
        }
        throw new pt0(b2.q("No main slice available for pack '", str, "'."));
    }
}
