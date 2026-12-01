package androidx.car.app.model;

import defpackage.b2;
import defpackage.gn1;
import defpackage.jj1;
import defpackage.yj;
import java.util.Iterator;
import java.util.List;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public final class RowSection extends Section<Row> {
    private final int mInitialSelectedIndex;

    private RowSection(Builder builder) {
        super(builder);
        this.mInitialSelectedIndex = builder.d;
    }

    @Override // androidx.car.app.model.Section
    public boolean equals(Object obj) {
        if (obj == null) {
            return false;
        }
        if (obj == this) {
            return true;
        }
        if (!(obj instanceof RowSection)) {
            return false;
        }
        RowSection rowSection = (RowSection) obj;
        return super.equals(rowSection) && this.mInitialSelectedIndex == rowSection.mInitialSelectedIndex;
    }

    public int getInitialSelectedIndex() {
        return this.mInitialSelectedIndex;
    }

    @Override // androidx.car.app.model.Section
    public int hashCode() {
        return Objects.hash(Integer.valueOf(super.hashCode()), Integer.valueOf(this.mInitialSelectedIndex));
    }

    public boolean isSelectionGroup() {
        return this.mInitialSelectedIndex >= 0;
    }

    @Override // androidx.car.app.model.Section
    public String toString() {
        StringBuilder sb = new StringBuilder("RowSection { initialSelectedIndex: ");
        sb.append(this.mInitialSelectedIndex);
        sb.append(", ");
        return b2.s(sb, super.toString(), " }");
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder extends Section.BaseBuilder<Row, Builder> {
        public int d = -1;

        public RowSection build() {
            if (this.d >= 0) {
                if (!this.a.isEmpty() && this.d >= this.a.size()) {
                    throw new IllegalArgumentException("The set initial selected index (" + this.d + ") cannot be larger than the size of the list (" + this.a.size() + ")");
                }
                Iterator it = this.a.iterator();
                while (it.hasNext()) {
                    if (((Row) it.next()).getToggle() != null) {
                        jj1.h("A row that has a toggle set cannot be added to a RowSection that has an onSelectedListener.");
                        return null;
                    }
                }
            }
            Iterator it2 = this.a.iterator();
            while (it2.hasNext()) {
                gn1.ROW_CONSTRAINTS_FULL_LIST.a((Row) it2.next());
            }
            return new RowSection(this);
        }

        /* JADX WARN: Type inference failed for: r0v1, types: [androidx.car.app.model.RowSection$Builder, java.lang.Object] */
        @Override // androidx.car.app.model.Section.BaseBuilder
        public /* bridge */ /* synthetic */ Builder clearItems() {
            return super.clearItems();
        }

        public Builder clearSelectionGroup() {
            this.d = -1;
            return this;
        }

        public Builder setAsSelectionGroup(int i) {
            this.d = i;
            return this;
        }

        /* JADX WARN: Type inference failed for: r0v1, types: [androidx.car.app.model.RowSection$Builder, java.lang.Object] */
        @Override // androidx.car.app.model.Section.BaseBuilder
        public /* bridge */ /* synthetic */ Builder setItems(List list) {
            return super.setItems(list);
        }

        /* JADX WARN: Type inference failed for: r0v1, types: [androidx.car.app.model.RowSection$Builder, java.lang.Object] */
        @Override // androidx.car.app.model.Section.BaseBuilder
        public /* bridge */ /* synthetic */ Builder setNoItemsMessage(CarText carText) {
            return super.setNoItemsMessage(carText);
        }

        /* JADX WARN: Type inference failed for: r0v1, types: [androidx.car.app.model.RowSection$Builder, java.lang.Object] */
        @Override // androidx.car.app.model.Section.BaseBuilder
        public /* bridge */ /* synthetic */ Builder setTitle(CarText carText) {
            return super.setTitle(carText);
        }

        /* JADX WARN: Type inference failed for: r0v1, types: [androidx.car.app.model.RowSection$Builder, java.lang.Object] */
        @Override // androidx.car.app.model.Section.BaseBuilder
        public /* bridge */ /* synthetic */ Builder setNoItemsMessage(CharSequence charSequence) {
            return super.setNoItemsMessage(charSequence);
        }

        /* JADX WARN: Type inference failed for: r0v1, types: [androidx.car.app.model.RowSection$Builder, java.lang.Object] */
        @Override // androidx.car.app.model.Section.BaseBuilder
        public /* bridge */ /* synthetic */ Builder setTitle(CharSequence charSequence) {
            return super.setTitle(charSequence);
        }
    }

    private RowSection() {
        this.mInitialSelectedIndex = -1;
    }
}
